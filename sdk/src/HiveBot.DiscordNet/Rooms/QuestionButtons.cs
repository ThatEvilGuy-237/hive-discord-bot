using Discord;
using HiveBot.Questions;

namespace HiveBot.DiscordNet.Rooms;

public sealed class QuestionButtons(BotWords words)
{
    public static MessageComponent None { get; } = new ComponentBuilder().Build();

    public MessageComponent MakeFor(OpenQuestion question)
    {
        return question.IsYesOrNo ? MakeYesAndNo(question) : MakeChoices(question);
    }

    private static string NameOf(ButtonKind kind, OpenQuestion question, int number = 0)
    {
        return new ButtonName(kind, question.Id, number).ToString();
    }

    private MessageComponent MakeYesAndNo(OpenQuestion question)
    {
        ComponentBuilder buttons = new ComponentBuilder();
        buttons.WithButton(words.Yes, NameOf(ButtonKind.Yes, question), ButtonStyle.Success);
        buttons.WithButton(words.No, NameOf(ButtonKind.No, question), ButtonStyle.Secondary);
        return buttons.Build();
    }

    private MessageComponent MakeChoices(OpenQuestion question)
    {
        ComponentBuilder buttons = new ComponentBuilder();
        for (int number = 0; number < question.Choices.Count; number += 1)
        {
            string choice = question.Choices[number].Shorten(DiscordLimits.Button);
            buttons.WithButton(choice, NameOf(ButtonKind.Pick, question, number), ButtonStyle.Primary);
        }

        if (question.Choices.Count == 0)
        {
            buttons.WithButton(words.Answer, NameOf(ButtonKind.Say, question), ButtonStyle.Primary);
        }
        else
        {
            buttons.WithButton(words.SomethingElse, NameOf(ButtonKind.Say, question), ButtonStyle.Secondary);
        }

        return buttons.Build();
    }
}
