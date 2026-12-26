using Discord;
using Discord.WebSocket;
using HiveBot.DiscordNet.Lines;
using HiveBot.DiscordNet.Listening;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Questions;
using HiveBot.Talking;
using Microsoft.Extensions.Logging;

namespace HiveBot.DiscordNet.Hands;

public sealed class Buttons(QuestionDesk questions, QuestionBook book, BotWords words, ILogger<Buttons> log) : IOnDiscord
{
    private const string Words = "words";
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
        if (ButtonName.Read(press.Data.CustomId) is not ButtonName button)
        {
            return;
        }

        Caller caller = PersonMaker.CallerOf(press.User);
        if (questions.Refuse(button.Question, caller) is string refusal)
        {
            await press.RespondAsync(refusal, ephemeral: true);
            return;
        }

        if (button.Kind == ButtonKind.Say)
        {
            await press.RespondWithModalAsync(FormFor(button.Question));
            return;
        }

        QuestionReply reply = button.Kind switch
        {
            ButtonKind.Yes => QuestionReply.Yes(button.Question, caller.Person),
            ButtonKind.Pick => QuestionReply.Say(button.Question, caller.Person, ChoiceOf(button)),
            _ => QuestionReply.No(button.Question, caller.Person),
        };
        await FinishAsync(press, reply, caller);
    }

    private async Task SendAsync(SocketModal form)
    {
        if (ButtonName.Read(form.Data.CustomId) is not ButtonName button)
        {
            return;
        }

        string said = form.Data.Components.FirstOrDefault((SocketMessageComponentData one) => one.CustomId == Words)?.Value?.Trim() ?? string.Empty;
        Caller caller = PersonMaker.CallerOf(form.User);
        await FinishAsync(form, QuestionReply.Say(button.Question, caller.Person, said), caller);
    }

    private string ChoiceOf(ButtonName button)
    {
        return book.Find(button.Question)?.Choices.ElementAtOrDefault(button.Number) ?? string.Empty;
    }

    private async Task FinishAsync(IDiscordInteraction what, QuestionReply reply, Caller caller)
    {
        if (questions.Answer(reply, caller) is string refusal)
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
        ModalBuilder form = new ModalBuilder(title, new ButtonName(ButtonKind.Say, id).ToString());
        form.AddTextInput(words.Answer, Words, TextInputStyle.Paragraph, minLength: 1, maxLength: LongestAnswer, required: true);
        return form.Build();
    }
}
