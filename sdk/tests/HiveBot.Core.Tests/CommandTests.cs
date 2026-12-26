using HiveBot.Channels;
using HiveBot.Commands;
using HiveBot.Hive;
using HiveBot.Listening;
using HiveBot.Tests.Stage;

namespace HiveBot.Tests;

public sealed class CommandTests : IAsyncLifetime
{
    private static readonly Talk MiraInTheAttic = new Talk(TestBot.Mira, TestBot.Attic);

    private TestBot bot = null!;

    private CommandBook Book => bot.Get<CommandBook>();

    public async Task InitializeAsync()
    {
        bot = await TestBot.StartAsync(null, (services) => services.AddCommands<TestCommands>());
    }

    public async Task DisposeAsync()
    {
        await bot.DisposeAsync();
    }

    [Fact]
    public void AMethodIsACommand()
    {
        OwnCommand order = Assert.Single(Book.All, (OwnCommand one) => one.Name == "order");
        Assert.Equal(["what", "how-many", "size", "warm"], order.Options.Select((OwnOption one) => one.Name));
        Assert.Equal([OptionKind.Text, OptionKind.WholeNumber, OptionKind.Text, OptionKind.YesOrNo], order.Options.Select((OwnOption one) => one.Kind));
        Assert.Equal([true, false, false, false], order.Options.Select((OwnOption one) => one.IsNeeded));
        Assert.Equal(["Small", "Large"], order.Options[2].Choices);
        Assert.Equal(["about", "ask", "break", "forget-me", "listen-again", "order", "secret"], Book.All.Select((OwnCommand one) => one.Name).Order());
    }

    [Theory]
    [InlineData("/order crisps", "Mira: 1 Large crisps")]
    [InlineData("/order what:hot soup how-many:3 warm:true", "Mira: 3 Large hot soup, warm")]
    [InlineData("/order how-many:2 what:tea: green size:small", "Mira: 2 Small tea: green")]
    [InlineData("/order how-many:lots what:tea", "\"lots\" does not fit \"how-many\".")]
    [InlineData("/order", "It still needs \"what\".")]
    [InlineData("/nothing", "There is no command /nothing.")]
    public async Task ATypedCommandWorksLikeOnDiscord(string typed, string expected)
    {
        TypedCommand command = TypedCommand.Read(typed, Book.All)!;
        Assert.Equal(expected, (await Book.RunAsync(command.Name, command.Given, MiraInTheAttic, CancellationToken.None)).Text);
    }

    [Fact]
    public void OrdinaryWordsAreNoCommand()
    {
        Assert.Null(TypedCommand.Read("either/or", Book.All));
        Assert.Null(TypedCommand.Read("/ hello", Book.All));
    }

    [Fact]
    public async Task ACommandThatBreaksIsWrittenDown()
    {
        CommandAnswer answer = await Book.RunAsync("break", new Dictionary<string, object>(), MiraInTheAttic, CancellationToken.None);
        Assert.Equal((true, "That went wrong. The people who look after this bot can see why."), (answer.IsOnlyForYou, answer.Text));
        Assert.Equal("/break: The oven is broken.", bot.Diary.Single().Text);
        answer = await Book.RunAsync("secret", new Dictionary<string, object> { ["about"] = TestBot.Jeff }, MiraInTheAttic, CancellationToken.None);
        Assert.Equal((true, "About Jeff"), (answer.IsOnlyForYou, answer.Text));
    }

    [Fact]
    public async Task ACommandCanAskTheAgent()
    {
        Assert.Equal("No agent looks after this channel.", await AskAsync("hello?"));
        await bot.UseAsync(SpeakWay.WhenAsked);
        bot.Hive.NextSays("Worms, mostly.");
        Assert.Equal("Worms, mostly.", await AskAsync("what do ravens eat?"));
        Assert.Empty(bot.Room.Said);
        await bot.HappensAsync("Mira asks raven: what do ravens eat?");
    }

    [Fact]
    public async Task EverybodyCanBeForgotten()
    {
        await bot.UseAsync(SpeakWay.WhenAsked, true);
        await Book.RunAsync("forget-me", new Dictionary<string, object>(), MiraInTheAttic, CancellationToken.None);
        Assert.True(bot.Get<LeftOutBook>().Has(TestBot.Mira.Id));
        await bot.HappensAsync("raven forgets 1");
        await Book.RunAsync("listen-again", new Dictionary<string, object>(), MiraInTheAttic, CancellationToken.None);
        Assert.False(bot.Get<LeftOutBook>().Has(TestBot.Mira.Id));
    }

    [Fact]
    public async Task AboutSaysWhatHappensWithYourWords()
    {
        Assert.Contains("No agent looks after this channel", await AboutAsync());
        await bot.UseAsync(SpeakWay.SomethingToAdd);
        bot.Get<KnownAgents>().Are(await bot.Hive.ListAgentsAsync(CancellationToken.None), new Uri("https://hive.test/api"));
        string about = await AboutAsync();
        Assert.Contains("**Old raven**", about);
        Assert.Contains("joins in when it has something to add", about);
        Assert.Contains("It also hears what you say to each other", about);
        Assert.Contains("hive.test", about);
        Assert.Contains("remembers", about);
        Assert.DoesNotContain("{", about);
    }

    private async Task<string> AskAsync(string question)
    {
        return (await Book.RunAsync("ask", new Dictionary<string, object> { ["question"] = question }, MiraInTheAttic, CancellationToken.None)).Text;
    }

    private async Task<string> AboutAsync()
    {
        return (await Book.RunAsync("about", new Dictionary<string, object>(), MiraInTheAttic, CancellationToken.None)).Text;
    }
}
