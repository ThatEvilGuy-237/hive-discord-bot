using System.Net;
using Discord;
using Discord.Net;
using Discord.Webhook;
using Discord.WebSocket;
using HiveBot.DiscordNet.Lines;
using HiveBot.Hive;
using HiveBot.Questions;
using HiveBot.Speaking;

namespace HiveBot.DiscordNet.Rooms;

public sealed class DiscordRoom(IMessageChannel channel, OwnFaces faces, KnownAgents agents, BotWords words) : IRoom
{
    private const int LongestMessage = 2000;
    private const int LongestButton = 80;

    public IDisposable ShowTyping()
    {
        return channel.EnterTypingState();
    }

    public Task SayAsync(Speech speech, CancellationToken stop)
    {
        return TryAsync(() => SpeakAsync(speech, stop));
    }

    public async Task<string> AskAsync(OpenQuestion question, CancellationToken stop)
    {
        IUserMessage? message = null;
        await TryAsync(async () => message = await channel.SendMessageAsync(TextOf(question), allowedMentions: Quietly(), components: ButtonsOf(question)));
        return message!.Id.ToString();
    }

    public async Task CloseAsync(OpenQuestion question, string outcome, CancellationToken stop)
    {
        if (!ulong.TryParse(question.MessageId, out ulong id))
        {
            return;
        }

        await TryAsync(() => channel.ModifyMessageAsync(id, (MessageProperties message) =>
        {
            message.Content = $"{TextOf(question)}\n-# {outcome}";
            message.Components = new ComponentBuilder().Build();
            message.AllowedMentions = Quietly();
        }));
    }

    private static AllowedMentions Quietly()
    {
        AllowedMentions quiet = new AllowedMentions(AllowedMentionTypes.None);
        quiet.MentionRepliedUser = false;
        return quiet;
    }

    private static string NameOf(ButtonKind kind, OpenQuestion question, int number = 0)
    {
        return new ButtonName(kind, question.Id, number).ToString();
    }

    private static string Shorten(string text)
    {
        return text.Length <= LongestButton ? text : text[..(LongestButton - 1)] + "…";
    }

    private async Task TryAsync(Func<Task> speak)
    {
        try
        {
            await speak();
        }
        catch (HttpException refused) when (refused.HttpCode == HttpStatusCode.Forbidden)
        {
            throw new DiscordRefusedException($"The bot may not write in #{channel.Name}. Give it the rights \"View Channel\" and \"Send Messages\" there.", refused);
        }
        catch (HttpException refused)
        {
            throw new DiscordRefusedException(DiscordTroubles.WordsOf(refused), refused);
        }
    }

    private async Task SpeakAsync(Speech speech, CancellationToken stop)
    {
        IReadOnlyList<string> parts = LongText.Split(speech.Text, LongestMessage);
        DiscordWebhookClient? face = await faces.InAsync(channel, speech.Agent, stop);
        if (face is not null && await SpeaksAsync(face, parts, speech.Agent))
        {
            return;
        }

        MessageReference? before = ulong.TryParse(speech.AnswerTo, out ulong id) ? new MessageReference(id, failIfNotExists: false) : null;
        foreach (string part in parts)
        {
            await channel.SendMessageAsync(part, allowedMentions: Quietly(), messageReference: before);
            before = null;
        }
    }

    private async Task<bool> SpeaksAsync(DiscordWebhookClient face, IReadOnlyList<string> parts, string agent)
    {
        try
        {
            foreach (string part in parts)
            {
                await face.SendMessageAsync(part, allowedMentions: Quietly(), threadId: channel is SocketThreadChannel ? channel.Id : null);
            }

            return true;
        }
        catch (HttpException gone) when (gone.HttpCode == HttpStatusCode.NotFound)
        {
            faces.Lose(channel, agent);
            return false;
        }
    }

    private string TextOf(OpenQuestion question)
    {
        string text = faces.AreOn ? $"**{agents.NameOf(question.Agent)}**\n{question.Text}" : question.Text;
        return LongText.Split(text, LongestMessage / 2)[0];
    }

    private MessageComponent ButtonsOf(OpenQuestion question)
    {
        ComponentBuilder buttons = new ComponentBuilder();
        if (question.IsYesOrNo)
        {
            buttons.WithButton(words.Yes, NameOf(ButtonKind.Yes, question), ButtonStyle.Success);
            buttons.WithButton(words.No, NameOf(ButtonKind.No, question), ButtonStyle.Secondary);
            return buttons.Build();
        }

        for (int number = 0; number < question.Choices.Count; number += 1)
        {
            buttons.WithButton(Shorten(question.Choices[number]), NameOf(ButtonKind.Pick, question, number), ButtonStyle.Primary);
        }

        string own = question.Choices.Count == 0 ? words.Answer : words.SomethingElse;
        buttons.WithButton(own, NameOf(ButtonKind.Say, question), question.Choices.Count == 0 ? ButtonStyle.Primary : ButtonStyle.Secondary);
        return buttons.Build();
    }
}
