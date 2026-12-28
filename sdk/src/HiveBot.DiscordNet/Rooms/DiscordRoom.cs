using System.Net;
using Discord;
using Discord.Net;
using Discord.Webhook;
using Discord.WebSocket;
using HiveBot.DiscordNet.Connection;
using HiveBot.Hive;
using HiveBot.Ids;
using HiveBot.Questions;
using HiveBot.Speaking;

namespace HiveBot.DiscordNet.Rooms;

public sealed class DiscordRoom(
    IMessageChannel channel,
    AgentWebhooks webhooks,
    KnownAgents agents,
    MentionWriter mentions,
    QuestionButtons buttons)
    : IRoom
{
    private const int LongestQuestion = DiscordLimits.Message / 2;
    private const int MostPings = 5;

    public IDisposable ShowTyping()
    {
        return channel.EnterTypingState();
    }

    public Task SayAsync(Speech speech, CancellationToken stop)
    {
        return TryAsync(() => SpeakAsync(speech, stop));
    }

    public async Task<MessageId> AskAsync(OpenQuestion question, CancellationToken stop)
    {
        IUserMessage? message = null;
        await TryAsync(async () => message = await SendQuestionAsync(question));
        return new MessageId(message!.Id.ToString());
    }

    public async Task CloseAsync(OpenQuestion question, string outcome, CancellationToken stop)
    {
        bool isShown = ulong.TryParse(question.MessageId?.Text, out ulong id);
        if (isShown)
        {
            string text = $"{WriteQuestion(question)}\n-# {outcome}";
            await TryAsync(() => channel.ModifyMessageAsync(id, (MessageProperties message) => Close(message, text)));
        }
    }

    private static AllowedMentions Quietly()
    {
        AllowedMentions quiet = new AllowedMentions(AllowedMentionTypes.None);
        quiet.MentionRepliedUser = false;
        return quiet;
    }

    private static AllowedMentions OnlyFor(IReadOnlyList<ulong> named)
    {
        AllowedMentions few = Quietly();
        few.UserIds = [.. named.Take(MostPings)];
        return few;
    }

    private static void Close(MessageProperties message, string text)
    {
        message.Content = text;
        message.Components = QuestionButtons.None;
        message.AllowedMentions = Quietly();
    }

    private static MessageReference? ReferTo(MessageId? message)
    {
        bool isKnown = ulong.TryParse(message?.Text, out ulong id);
        return isKnown ? new MessageReference(id, failIfNotExists: false) : null;
    }

    private Task<IUserMessage> SendQuestionAsync(OpenQuestion question)
    {
        return channel.SendMessageAsync(WriteQuestion(question), allowedMentions: Quietly(), components: buttons.MakeFor(question));
    }

    private async Task TryAsync(Func<Task> speak)
    {
        try
        {
            await speak();
        }
        catch (HttpException refused) when (refused.HttpCode == HttpStatusCode.Forbidden)
        {
            string words = $"The bot may not write in #{channel.Name}. Give it the rights \"View Channel\" and \"Send Messages\" there.";
            throw new DiscordRefusedException(words, refused);
        }
        catch (HttpException refused)
        {
            throw new DiscordRefusedException(DiscordTroubles.Describe(refused), refused);
        }
    }

    private async Task SpeakAsync(Speech speech, CancellationToken stop)
    {
        WrittenText written = await mentions.WriteAsync(speech.Text, channel, stop);
        IReadOnlyList<string> parts = LongText.Split(written.Text, DiscordLimits.Message);
        AllowedMentions pings = OnlyFor(written.Named);
        DiscordWebhookClient? webhook = await webhooks.FindAsync(channel, speech.Agent, stop);
        bool isSaid = webhook is not null && await TrySpeakingAsTheAgentAsync(webhook, parts, pings, speech.Agent);
        if (!isSaid)
        {
            await SpeakAsTheBotAsync(parts, pings, speech.AnswerTo);
        }
    }

    private async Task SpeakAsTheBotAsync(IReadOnlyList<string> parts, AllowedMentions pings, MessageId? answerTo)
    {
        MessageReference? reference = ReferTo(answerTo);
        foreach (string part in parts)
        {
            await channel.SendMessageAsync(part, allowedMentions: pings, messageReference: reference);
            reference = null;
        }
    }

    private async Task<bool> TrySpeakingAsTheAgentAsync(
        DiscordWebhookClient webhook,
        IReadOnlyList<string> parts,
        AllowedMentions pings,
        AgentId agent)
    {
        ulong? thread = channel is SocketThreadChannel ? channel.Id : null;
        try
        {
            foreach (string part in parts)
            {
                await webhook.SendMessageAsync(part, allowedMentions: pings, threadId: thread);
            }

            return true;
        }
        catch (HttpException gone) when (gone.HttpCode == HttpStatusCode.NotFound)
        {
            webhooks.Forget(channel, agent);
            return false;
        }
    }

    private string WriteQuestion(OpenQuestion question)
    {
        string text = webhooks.IsOn ? $"**{agents.NameOf(question.Agent)}**\n{question.Text}" : question.Text;
        return LongText.Split(text, LongestQuestion)[0];
    }
}
