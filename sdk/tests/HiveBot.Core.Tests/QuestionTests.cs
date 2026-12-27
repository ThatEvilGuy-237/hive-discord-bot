using HiveBot.Channels;
using HiveBot.Context;
using HiveBot.Diaries;
using HiveBot.Questions;
using HiveBot.Speaking;
using HiveBot.Tests.Stage;

namespace HiveBot.Tests;

public sealed class QuestionTests : IAsyncLifetime
{
    private static readonly Caller MiraPresses = new Caller(TestBot.Mira, false, []);
    private static readonly Caller JeffPresses = new Caller(TestBot.Jeff, false, []);

    private TestBot bot = null!;

    private AnswerReceiver Answers => bot.Get<AnswerReceiver>();

    public async Task InitializeAsync()
    {
        bot = await TestBot.StartAsync();
        await bot.UseAsync(SpeakWay.WhenAsked);
    }

    public async Task DisposeAsync()
    {
        await bot.DisposeAsync();
    }

    [Fact]
    public async Task AYesLetsItGoOnAndOnlyOnce()
    {
        OpenQuestion question = await AskAsync();
        bot.Hive.NextSays("Crisps are on the list.");
        Assert.Equal("Only Mira or somebody who looks after this server can answer this.", Answers.TakeOrRefuse(QuestionReply.Yes(question.Id, TestBot.Jeff), JeffPresses));
        Assert.Null(Answers.TakeOrRefuse(QuestionReply.Yes(question.Id, TestBot.Mira), MiraPresses));
        Assert.Equal("This has its answer already.", Answers.TakeOrRefuse(QuestionReply.No(question.Id, TestBot.Mira), MiraPresses));
        await bot.SaysAsync("? May I do this?", "! Mira said yes.", "[m1] Crisps are on the list.");
        await bot.HappensAsync("Mira asks raven: put crisps on the list", "Mira says yes");
        Assert.Empty(bot.Get<QuestionStore>().All);
        Assert.Equal([DiaryKind.AskedFirst, DiaryKind.GotAReply, DiaryKind.Answered], bot.Diary.Select((DiaryEntry entry) => entry.Kind));
    }

    [Fact]
    public async Task APressInTheMomentTheQuestionAppearsCountsAtOnce()
    {
        OpenQuestion question = bot.Hive.NextAsks(TestBot.Attic, TestBot.Mira, bot.Time.GetUtcNow());
        bot.Room.WhileItAsks = () => Assert.Null(Answers.TakeOrRefuse(QuestionReply.Yes(question.Id, TestBot.Mira), MiraPresses));
        bot.Say(TestBot.Mira, "put crisps on the list", true);
        await bot.SaysAsync("? May I do this?", "! Mira said yes.", "[m1] Kraa.");
    }

    [Fact]
    public async Task OneQuestionCanFollowTheOther()
    {
        OpenQuestion first = await AskAsync();
        OpenQuestion second = bot.Hive.NextAsks(TestBot.Attic, TestBot.Mira, bot.Time.GetUtcNow(), "And the beer?");
        Answers.TakeOrRefuse(QuestionReply.Yes(first.Id, TestBot.Mira), MiraPresses);
        await bot.SaysAsync("? May I do this?", "! Mira said yes.", "? And the beer?");
        Answers.TakeOrRefuse(QuestionReply.No(second.Id, TestBot.Mira), MiraPresses);
        await bot.SaysAsync("? May I do this?", "! Mira said yes.", "? And the beer?", "! Mira said no.", "[m1] Kraa.");
    }

    [Fact]
    public async Task OthersHearThatTheyHaveToWaitAndThenGetTheirTurn()
    {
        OpenQuestion question = await AskAsync();
        bot.Say(TestBot.Jeff, "what time is it?", true);
        await bot.SaysAsync("? May I do this?", "[m2] I first need an answer to my question up there. Then it is your turn.");
        await bot.PassAsync(1);
        bot.Hive.NextSays("Then not.");
        bot.Hive.NextSays("Nine.");
        Answers.TakeOrRefuse(QuestionReply.No(question.Id, TestBot.Mira), MiraPresses);
        await bot.SaysAsync("? May I do this?", "[m2] I first need an answer to my question up there. Then it is your turn.", "! Mira said no.", "[m1] Then not.", "[m2] Nine.");
    }

    [Fact]
    public async Task WithoutAnAnswerItLeavesIt()
    {
        await AskAsync();
        await bot.PassAsync(599);
        Assert.Single(bot.Room.Said);
        await bot.PassAsync(2);
        await bot.SaysAsync("? May I do this?", "! Nobody answered, so I left it.");
        await bot.HappensAsync("Mira asks raven: put crisps on the list", "withdraw");
        bot.Say(TestBot.Jeff, "raven?", true);
        await bot.SaysAsync("? May I do this?", "! Nobody answered, so I left it.", "[m2] Kraa.");
    }

    [Fact]
    public async Task StartingOverDropsTheQuestion()
    {
        await AskAsync();
        bot.Say(TestBot.Jeff, "me first", true);
        await bot.SaysAsync("? May I do this?", "[m2] I first need an answer to my question up there. Then it is your turn.");
        bot.Get<PlaceWorkers>().Of(TestBot.Attic).StartOver();
        bot.Say(TestBot.Jeff, "raven?", true);
        await bot.SaysAsync("? May I do this?", "[m2] I first need an answer to my question up there. Then it is your turn.", "[m3] Kraa.");
        await bot.HappensAsync("Mira asks raven: put crisps on the list", "withdraw", "Jeff asks raven: raven?");
        Assert.Empty(bot.Get<QuestionStore>().All);
    }

    [Fact]
    public async Task AnAnswerInTheHiveCountsToo()
    {
        await AskAsync();
        bot.Hive.NextSays("Done, it is on the list.");
        bot.Hive.Waits = false;
        await bot.PassAsync(21);
        await bot.SaysAsync("? May I do this?", "! Somebody answered this in the Hive.", "[m1] Done, it is on the list.");
    }

    [Fact]
    public async Task AQuestionSurvivesARestart()
    {
        OpenQuestion question = await AskAsync();
        Assert.Equal("message-7", bot.Get<QuestionStore>().Find(question.Id)?.MessageId?.Text);
        await bot.Get<PlaceWorkers>().CloseAsync();
        await using TestBot again = await TestBot.StartAsync(bot.Folder);
        again.Get<PlaceWorkers>().ResumeOpenQuestions();
        again.Hive.NextSays("Crisps are on the list.");
        Assert.Null(again.Get<AnswerReceiver>().TakeOrRefuse(QuestionReply.Yes(question.Id, TestBot.Mira), MiraPresses));
        await again.SaysAsync("! Mira said yes.", "Crisps are on the list.");
        Assert.Empty(again.Get<QuestionStore>().All);
    }

    [Fact]
    public async Task TheOwnerDecidesWhoMayAnswer()
    {
        OpenQuestion question = await AskAsync();
        Answers.Rule = new AnswerRule(WhoAnswers.OneRole, TestBot.Cooks, "Hosts");
        Assert.Equal("Only somebody with the role Hosts can answer this.", Answers.FindRefusal(question.Id, MiraPresses));
        Assert.Null(Answers.FindRefusal(question.Id, new Caller(TestBot.Jeff, false, [TestBot.Cooks])));
        Assert.Null(Answers.FindRefusal(question.Id, new Caller(TestBot.Jeff, true, [])));
        Answers.Rule = new AnswerRule(WhoAnswers.Everybody);
        Assert.Null(Answers.FindRefusal(question.Id, JeffPresses));
        Assert.Equal("This has its answer already.", Answers.FindRefusal(Guid.NewGuid(), JeffPresses));
    }

    private async Task<OpenQuestion> AskAsync()
    {
        OpenQuestion question = bot.Hive.NextAsks(TestBot.Attic, TestBot.Mira, bot.Time.GetUtcNow());
        bot.Say(TestBot.Mira, "put crisps on the list", true);
        await bot.SaysAsync("? May I do this?");
        await TestBot.UntilAsync(() => bot.Diary.Count == 1);
        return question;
    }
}
