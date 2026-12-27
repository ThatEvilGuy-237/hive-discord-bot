using Discord;
using Discord.WebSocket;
using HiveBot.Context;
using HiveBot.DiscordNet.Connection;
using HiveBot.DiscordNet.Messages;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Questions;
using Microsoft.Extensions.Logging;

namespace HiveBot.DiscordNet.Interactions;

public sealed class ButtonHandler(AnswerReceiver answers, QuestionStore openQuestions, BotWords words, ILogger<ButtonHandler> log) : IDiscordHandler
{
    private const string AnswerField = "words";
    private const int LongestAnswer = 1000;

    public void Attach(DiscordSocketClient client)
    {
        client.ButtonExecuted += (SocketMessageComponent press) => RunInBackground(press, () => PressAsync(press));
        client.ModalSubmitted += (SocketModal form) => RunInBackground(form, () => SendAsync(form));
    }

    private static string ReadAnswer(SocketModal form)
    {
        SocketMessageComponentData? field = form.Data.Components.FirstOrDefault((SocketMessageComponentData field) => field.CustomId == AnswerField);
        return field?.Value?.Trim() ?? string.Empty;
    }

    private Task RunInBackground(IDiscordInteraction interaction, Func<Task> work)
    {
        _ = Task.Run(() => TryAsync(interaction, work));
        return Task.CompletedTask;
    }

    private async Task TryAsync(IDiscordInteraction interaction, Func<Task> work)
    {
        try
        {
            await work();
        }
        catch (Exception problem)
        {
            log.LogError(problem, "The press of {Person} got lost.", interaction.User.Username);
        }
    }

    private async Task PressAsync(SocketMessageComponent press)
    {
        ButtonName? button = ButtonName.Read(press.Data.CustomId);
        if (button is null)
        {
            return;
        }

        Caller caller = PersonMaker.CallerOf(press.User);
        string? refusal = answers.FindRefusal(button.Question, caller);
        if (refusal is not null)
        {
            await press.RespondAsync(refusal, ephemeral: true);
            return;
        }

        if (button.Kind == ButtonKind.Say)
        {
            await press.RespondWithModalAsync(MakeForm(button.Question));
            return;
        }

        await FinishAsync(press, ReplyWith(button, caller.Person), caller);
    }

    private async Task SendAsync(SocketModal form)
    {
        ButtonName? button = ButtonName.Read(form.Data.CustomId);
        if (button is null)
        {
            return;
        }

        Caller caller = PersonMaker.CallerOf(form.User);
        QuestionReply reply = QuestionReply.Say(button.Question, caller.Person, ReadAnswer(form));
        await FinishAsync(form, reply, caller);
    }

    private QuestionReply ReplyWith(ButtonName button, Person person)
    {
        return button.Kind switch
        {
            ButtonKind.Yes => QuestionReply.Yes(button.Question, person),
            ButtonKind.Pick => QuestionReply.Say(button.Question, person, ReadChoice(button)),
            _ => QuestionReply.No(button.Question, person),
        };
    }

    private string ReadChoice(ButtonName button)
    {
        OpenQuestion? question = openQuestions.Find(button.Question);
        return question?.Choices.ElementAtOrDefault(button.Number) ?? string.Empty;
    }

    private async Task FinishAsync(IDiscordInteraction interaction, QuestionReply reply, Caller caller)
    {
        string? refusal = answers.TakeOrRefuse(reply, caller);
        if (refusal is not null)
        {
            await interaction.RespondAsync(refusal, ephemeral: true);
            return;
        }

        await interaction.DeferAsync();
    }

    private Modal MakeForm(Guid id)
    {
        ButtonName name = new ButtonName(ButtonKind.Say, id);
        ModalBuilder form = new ModalBuilder(MakeTitle(id), name.ToString());
        form.AddTextInput(words.Answer, AnswerField, TextInputStyle.Paragraph, minLength: 1, maxLength: LongestAnswer, required: true);
        return form.Build();
    }

    private string MakeTitle(Guid id)
    {
        string? text = openQuestions.Find(id)?.Text;
        bool fits = text is not null && text.Length <= DiscordLimits.FormTitle;
        return fits ? text! : words.Answer;
    }
}
