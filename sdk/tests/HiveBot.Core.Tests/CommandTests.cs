using HiveBot.Channels;
using HiveBot.Commands;
using HiveBot.Context;
using HiveBot.Hive;
using HiveBot.Ids;
using HiveBot.Listening;
using HiveBot.Tests.Stage;
using Microsoft.Extensions.DependencyInjection;

namespace HiveBot.Tests;

public sealed class CommandTests : IAsyncLifetime
{
    private static readonly Caller Mira = new Caller(TestBot.Mira, false, []);

    private TestBot bot = null!;

    private CommandRegistry Commands => bot.Get<CommandRegistry>();

    public async Task InitializeAsync()
    {
        bot = await TestBot.StartAsync(null, (IServiceCollection services) => services.AddCommands<TestCommands>());
    }

    public async Task DisposeAsync()
    {
        await bot.DisposeAsync();
    }

    [Fact]
    public void AMethodIsACommand()
    {
        CommandInfo order = Assert.Single(Commands.All, (CommandInfo command) => command.Name == "order");
        Assert.Equal(["what", "how-many", "size", "warm"], order.Options.Select((OptionInfo option) => option.Name));
        Assert.Equal([OptionKind.Text, OptionKind.WholeNumber, OptionKind.Text, OptionKind.YesOrNo], order.Options.Select((OptionInfo option) => option.Kind));
        Assert.Equal([true, false, false, false], order.Options.Select((OptionInfo option) => option.IsNeeded));
        Assert.Equal(["Small", "Large"], order.Options[2].Choices);
        Assert.Equal(["about", "ask", "break", "close", "forget-me", "listen-again", "order", "secret"], Commands.All.Select((CommandInfo command) => command.Name).Order());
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
        TypedCommand command = TypedCommand.Read(typed, Commands.All)!;
        Assert.Equal(expected, (await Commands.RunAsync(command.Name, command.Given, Mira, TestBot.Attic, CancellationToken.None)).Text);
    }

    [Fact]
    public void OrdinaryWordsAreNoCommand()
    {
        Assert.Null(TypedCommand.Read("either/or", Commands.All));
        Assert.Null(TypedCommand.Read("/ hello", Commands.All));
    }

    [Fact]
    public async Task ACommandThatBreaksIsWrittenDown()
    {
        CommandAnswer answer = await Commands.RunAsync("break", new Dictionary<string, object>(), Mira, TestBot.Attic, CancellationToken.None);
        Assert.Equal((true, "That went wrong. The people who look after this bot can see why."), (answer.IsOnlyForYou, answer.Text));
        Assert.Equal("/break: The oven is broken.", bot.Diary.Single().Text);
        answer = await Commands.RunAsync("secret", Given("about", TestBot.Jeff), Mira, TestBot.Attic, CancellationToken.None);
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
    public async Task WhereNoAgentTalksAnotherOneCanAnswer()
    {
        bot.Get<OrderSettings>().Waiter = new Agent(TestBot.Raven, "Old raven");
        bot.Hive.NextSays("Worms, mostly.");
        Assert.Equal("Worms, mostly.", await AskAsync("what do ravens eat?"));
    }

    [Fact]
    public async Task WhoMayUseACommandIsUpToTheOwner()
    {
        Assert.Equal("Only somebody who looks after this server can use this.", await UseAsync("close", Mira));
        Assert.Equal("The kitchen is closed.", await UseAsync("close", new Caller(TestBot.Jeff, true, [])));
        await RuleAsync(new CommandRule("close") with { Who = WhoMayUse.OneRole, Role = new Role(TestBot.Cooks, "Cooks") });
        Assert.Equal("Only somebody with the role Cooks can use this.", await UseAsync("close", Mira));
        Assert.Equal("The kitchen is closed.", await UseAsync("close", new Caller(TestBot.Mira, false, [TestBot.Cooks])));
        await RuleAsync(new CommandRule("close") with { OnlyIn = [new Place(new PlaceId("5"), "kitchen", PlaceKind.Channel), new Place(new PlaceId("6"), "bar", PlaceKind.Channel)] });
        Assert.Equal("This works in #kitchen, #bar.", await UseAsync("close", Mira));
        Assert.Equal("The kitchen is closed.", await UseAsync("close", Mira, new Place(new PlaceId("8"), "orders", PlaceKind.Thread) with { Parent = new PlaceId("5") }));
    }

    [Fact]
    public async Task ACommandThatIsOffIsNotThereAndSomeAreAlwaysThere()
    {
        await RuleAsync(new CommandRule("close") with { IsOn = false });
        await RuleAsync(new CommandRule("about") with { IsOn = false });
        Assert.Equal("There is no command /close.", await UseAsync("close", new Caller(TestBot.Jeff, true, [])));
        Assert.Equal(["about", "ask", "break", "forget-me", "listen-again", "order", "secret"], Commands.On.Select((CommandInfo command) => command.Name).Order());
        await using TestBot again = await TestBot.StartAsync(bot.Folder, (IServiceCollection services) => services.AddCommands<TestCommands>());
        Assert.DoesNotContain(again.Get<CommandRegistry>().On, (CommandInfo command) => command.Name == "close");
    }

    [Fact]
    public async Task EverybodyCanBeForgotten()
    {
        await bot.UseAsync(SpeakWay.WhenAsked, true);
        await Commands.RunAsync("forget-me", new Dictionary<string, object>(), Mira, TestBot.Attic, CancellationToken.None);
        Assert.True(bot.Get<OptedOutPeople>().Has(TestBot.Mira.Id));
        await bot.HappensAsync("raven forgets 1");
        await Commands.RunAsync("listen-again", new Dictionary<string, object>(), Mira, TestBot.Attic, CancellationToken.None);
        Assert.False(bot.Get<OptedOutPeople>().Has(TestBot.Mira.Id));
    }

    [Fact]
    public async Task AboutSaysWhatHappensWithYourWords()
    {
        Assert.Contains("No agent looks after this channel", await AboutAsync());
        await bot.UseAsync(SpeakWay.SomethingToAdd);
        bot.Get<KnownAgents>().Replace(await bot.Hive.ListAgentsAsync(CancellationToken.None), new Uri("https://hive.test/api"));
        string about = await AboutAsync();
        Assert.Contains("**Old raven**", about);
        Assert.Contains("joins in when it has something to add", about);
        Assert.Contains("It also hears what you say to each other", about);
        Assert.Contains("hive.test", about);
        Assert.Contains("remembers", about);
        Assert.DoesNotContain("{", about);
    }

    private static Dictionary<string, object> Given(string name, object value)
    {
        Dictionary<string, object> given = [];
        given[name] = value;
        return given;
    }

    private async Task<string> UseAsync(string name, Caller caller, Place? place = null)
    {
        return (await Commands.RunAsync(name, new Dictionary<string, object>(), caller, place ?? TestBot.Attic, CancellationToken.None)).Text;
    }

    private Task RuleAsync(CommandRule rule)
    {
        return bot.Get<CommandRuleStore>().SaveAsync(rule, CancellationToken.None);
    }

    private async Task<string> AskAsync(string question)
    {
        return (await Commands.RunAsync("ask", Given("question", question), Mira, TestBot.Attic, CancellationToken.None)).Text;
    }

    private async Task<string> AboutAsync()
    {
        return (await Commands.RunAsync("about", new Dictionary<string, object>(), Mira, TestBot.Attic, CancellationToken.None)).Text;
    }
}
