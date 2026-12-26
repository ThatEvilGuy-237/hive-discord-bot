using Discord;
using Discord.WebSocket;
using HiveBot.DiscordNet.Lines;
using HiveBot.DiscordNet.Listening;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Questions;
using Microsoft.Extensions.Logging;

namespace HiveBot.DiscordNet.Hands;

public sealed class Buttons(QuestionDesk questions, QuestionBook book, BotWords words, ILogger<Buttons> log) : IOnDiscord
{
    private const int LongestTitle = 45;
    private const int LongestAnswer = 1000;

    public void Attach(DiscordSocketClient client)
    {
        client.ButtonExecuted += (SocketMessageComponent press) => Later(press, () => PressAsync(press));
        client.ModalSubmitted += (SocketModal form) => Later(form, () => SendAsync(form));
    }

    public Task BeginAsync(DiscordSocketClient client)
    {
        return Task.CompletedTask;
    }

    private Task Later(IDiscordInteraction what, Func<Task> work)
    {
        _ = Task.Run(async () =>
        {
            try
            {
                await work();
            }
            catch (Exception problem)
            {
                log.LogError(problem, "The press of {Person} got lost.", what.User.Username);
            }
        });
        return Task.CompletedTask;
    }

    private async Task PressAsync(SocketMessageComponent press)
    {
        if (ButtonNames.Read(press.Data.CustomId) is not (string what, int number, Guid id))
        {
            return;
        }

        Presser presser = PersonMaker.PresserOf(press.User);
        if (questions.Refuse(id, presser) is string refusal)
        {
            await press.RespondAsync(refusal, ephemeral: true);
            return;
        }

        if (what == ButtonNames.Say)
        {
            await press.RespondWithModalAsync(FormFor(id));
            return;
        }

        QuestionReply reply = what switch
        {
            ButtonNames.Yes => QuestionReply.Yes(id, presser.Person),
            ButtonNames.Pick => QuestionReply.Say(id, presser.Person, book.Find(id)?.Choices.ElementAtOrDefault(number) ?? string.Empty),
            _ => QuestionReply.No(id, presser.Person),
        };
        await FinishAsync(press, reply, presser);
    }

    private async Task SendAsync(SocketModal form)
    {
        if (ButtonNames.Read(form.Data.CustomId) is not (_, _, Guid id))
        {
            return;
        }

        string said = form.Data.Components.FirstOrDefault((SocketMessageComponentData one) => one.CustomId == ButtonNames.Words)?.Value?.Trim() ?? string.Empty;
        Presser presser = PersonMaker.PresserOf(form.User);
        await FinishAsync(form, QuestionReply.Say(id, presser.Person, said), presser);
    }

    private async Task FinishAsync(IDiscordInteraction what, QuestionReply reply, Presser presser)
    {
        if (questions.Answer(reply, presser) is string refusal)
        {
            await what.RespondAsync(refusal, ephemeral: true);
            return;
        }

        await what.DeferAsync();
    }

    private Modal FormFor(Guid id)
    {
        OpenQuestion? question = book.Find(id);
        string title = question is null || question.Text.Length > LongestTitle ? words.Answer : question.Text;
        ModalBuilder form = new ModalBuilder(title, question is null ? "gone" : ButtonNames.Of(ButtonNames.Say, question));
        form.AddTextInput(words.Answer, ButtonNames.Words, TextInputStyle.Paragraph, minLength: 1, maxLength: LongestAnswer, required: true);
        return form.Build();
    }
}
