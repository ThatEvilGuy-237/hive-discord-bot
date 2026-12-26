using System.Text.Json;
using Hive.Client;
using Hive.Contracts.Runs;
using Hive.Contracts.Runs.Events;
using HiveBot.Hive;
using HiveBot.Questions;

namespace HiveBot.Tests;

public sealed class WritingTests
{
    private static readonly Talk Talk = new Talk(new Person("7", "Mira"), new Place("5", "kitchen", PlaceKind.Channel));
    private static readonly QuestionWriter Writer = new QuestionWriter(new BotWords(), TimeProvider.System);

    [Fact]
    public void ACarefulAgentSaysWhatItWantsToDo()
    {
        string longText = new string('a', 400);
        OpenQuestion question = Writer.Write(Waits("before-tool", null, $$"""{ "thing": "an apple pie", "how_many": 2, "note": "{{longText}}" }"""), "raven", Talk);
        Assert.True(question.IsYesOrNo);
        Assert.Empty(question.Choices);
        Assert.Equal($"May I do this?\n**Bring to party**\nThing: an apple pie\nHow many: 2\nNote: {new string('a', 299)}…", question.Text);
        Assert.Equal(("raven", "w1", "token", "Mira", "kitchen"), (question.Agent, question.Wait.Id, question.Wait.Token, question.Asker.Name, question.Place.Name));
    }

    [Fact]
    public void AQuestionKeepsRoomForAnotherAnswer()
    {
        OpenQuestion question = Writer.Write(Waits(null, "Which day?", """{ "choices": ["Mon", "Tue", 3, "Wed", "Thu", "Fri"] }"""), "raven", Talk);
        Assert.False(question.IsYesOrNo);
        Assert.Equal("Which day?", question.Text);
        Assert.Equal(["Mon", "Tue", "Wed", "Thu"], question.Choices);
        Assert.Empty(Writer.Write(Waits(null, "Which day?", """{ "choices": "Monday" }"""), "raven", Talk).Choices);
        Assert.Empty(Writer.Write(Waits(null, "Which day?", "[1]"), "raven", Talk).Choices);
    }

    [Fact]
    public void ARunThatWaitsForAProgramIsNoQuestion()
    {
        RunView run = new RunView();
        run.Waits = [new WaitView("w1", WaitParties.Caller, null, null, null, null)];
        Assert.Throws<InvalidOperationException>(() => Writer.Write(run, "raven", Talk));
        Assert.Throws<InvalidOperationException>(() => Writer.Write(new RunView(), "raven", Talk));
    }

    [Fact]
    public void OnlyAYesLetsTheAgentGoOn()
    {
        OpenQuestion permission = Writer.Write(Waits("before-tool", null, "{}"), "raven", Talk);
        Assert.Same(RunAnswer.GoOn, AnswerWriter.Write(permission, QuestionReply.Yes(permission.Id, Talk.Person)));
        Assert.NotSame(RunAnswer.GoOn, AnswerWriter.Write(permission, QuestionReply.No(permission.Id, Talk.Person)));
        Assert.NotSame(RunAnswer.GoOn, AnswerWriter.Write(permission with { IsYesOrNo = false }, QuestionReply.Yes(permission.Id, Talk.Person)));
    }

    [Theory]
    [InlineData("Done.\n\nA person approved this: pie.", "Done.")]
    [InlineData("Done.", "Done.")]
    public void TheNoteOfTheHiveIsNotSaidAloud(string text, string expected)
    {
        Assert.Equal(expected, ApprovalNote.RemoveFrom(text));
    }

    [Theory]
    [InlineData("short", 5, "short")]
    [InlineData("longer", 5, "long…")]
    [InlineData("abc😀d", 5, "abc…")]
    public void ALongTextIsShortened(string text, int longest, string expected)
    {
        Assert.Equal(expected, text.Shorten(longest));
    }

    private static RunView Waits(string? moment, string? question, string arguments)
    {
        ToolView tool = new ToolView("t1", "bring_to_party", JsonSerializer.Deserialize<JsonElement>(arguments));
        RunView run = new RunView();
        run.Id = Guid.NewGuid();
        run.Waits = [new WaitView("w1", WaitParties.Person, moment, question, tool, null, "token")];
        return run;
    }
}
