using System.Text.Json;
using HiveBot.Settings;
using HiveBot.Tests.Stage;
using Microsoft.Extensions.DependencyInjection;

namespace HiveBot.Tests;

public sealed class SettingTests : IAsyncLifetime
{
    private readonly PretendPicks picks = new PretendPicks();

    private TestBot bot = null!;

    private OwnSettingsBook Book => bot.Get<OwnSettingsBook>();

    private OwnSettings Order => Book.Find("order")!;

    private OrderSettings Now => bot.Get<OrderSettings>();

    public async Task InitializeAsync()
    {
        bot = await TestBot.StartAsync(null, (IServiceCollection services) => services.AddCommands<TestCommands>());
    }

    public async Task DisposeAsync()
    {
        await bot.DisposeAsync();
    }

    [Fact]
    public void EveryPropertyBecomesItsOwnKindOfField()
    {
        Assert.Equal(
            [
                "isOpen Switch", "most WholeNumber", "tip Number", "thanks Text", "speed Choice", "wait Time", "menu List", "kitchen Channel", "cooks Role many", "waiter Agent", "key Secret",
            ],
            Order.All.Select((OwnSetting one) => $"{one.Name} {one.Kind}{(one.IsMany && one.Kind != SettingKind.List ? " many" : string.Empty)}"));
        OwnSetting most = Order.All[1];
        Assert.Equal(("Most of one thing", "For one person.", 1, 10), (most.Title, most.Hint, most.Least, most.Most));
        Assert.Equal(["{name}", "{what}"], Order.All[3].Marks);
        Assert.Equal([new SettingChoice("no-hurry", "No hurry"), new SettingChoice("fast", "As fast as you can")], Order.All[4].Choices);
        Assert.Equal((30, 7200), (Order.All[5].Least, Order.All[5].Most));
        Assert.Equal("Money", Order.All[2].Group);
        Assert.Same(Order, Book.Of(typeof(TestCommands)));
    }

    [Fact]
    public async Task WhatIsChosenCountsAtOnceAndAfterARestart()
    {
        await SaveAsync("""
            { "isOpen": false, "most": 7, "tip": 1.5, "thanks": " Coming. ", "speed": "fast", "wait": 90, "menu": ["soup", " ", "cake "], "kitchen": "77", "cooks": ["9"], "waiter": "raven" }
            """);
        Assert.Equal((false, 7, 1.5, "Coming.", OrderSettings.Hurry.Fast), (Now.IsOpen, Now.Most, Now.Tip, Now.Thanks, Now.Speed));
        Assert.Equal(TimeSpan.FromSeconds(90), Now.Wait);
        Assert.Equal(["soup", "cake"], Now.Menu);
        Assert.Equal("attic", Now.Kitchen!.Name);
        Assert.Equal([new Role("9", "Cooks")], Now.Cooks);
        Assert.Equal(new Agent("raven", "Old raven"), Now.Waiter);
        Assert.Equal("90", Order.NowOf(Order.All[5]).ToString());

        await using TestBot again = await TestBot.StartAsync(bot.Folder, (IServiceCollection services) => services.AddCommands<TestCommands>());
        OrderSettings kept = again.Get<OrderSettings>();
        Assert.Equal((false, 7, 1.5, "Coming.", OrderSettings.Hurry.Fast), (kept.IsOpen, kept.Most, kept.Tip, kept.Thanks, kept.Speed));
        Assert.Equal((TimeSpan.FromSeconds(90), "attic", "Old raven"), (kept.Wait, kept.Kitchen!.Name, kept.Waiter!.Name));
        Assert.Equal(["soup", "cake"], kept.Menu);
    }

    [Fact]
    public async Task OnlyWhatDiffersFromTheCodeIsKept()
    {
        await SaveAsync("""{ "most": 7, "wait": 600, "thanks": "Thanks, {name}! {what} is coming." }""");
        Assert.Equal("""{"order":{"most":7}}""", await KeptAsync());
        Assert.False(Order.IsUsual(Order.All[1]));
        await SaveAsync("""{ "most": 5 }""");
        Assert.Equal("""{"order":{}}""", await KeptAsync());
        Assert.True(Order.IsUsual(Order.All[1]));
        await SaveAsync("""{ "kitchen": "77" }""");
        await SaveAsync("""{ "kitchen": null }""");
        Assert.Null(Now.Kitchen);
    }

    [Fact]
    public async Task ASecretIsSealedAndNeverShown()
    {
        OwnSetting key = Order.All[^1];
        Assert.Equal(JsonValueKind.False, Order.NowOf(key).ValueKind);
        await SaveAsync("""{ "key": " abc123 " }""");
        Assert.Equal("abc123", Now.Key);
        Assert.Equal(JsonValueKind.True, Order.NowOf(key).ValueKind);
        Assert.Equal("""{"order":{"key":"321cba"}}""", await KeptAsync());
        await using TestBot again = await TestBot.StartAsync(bot.Folder, (IServiceCollection services) => services.AddCommands<TestCommands>());
        Assert.Equal("abc123", again.Get<OrderSettings>().Key);
        await SaveAsync("""{ "key": "" }""");
        Assert.Equal("""{"order":{}}""", await KeptAsync());
    }

    [Theory]
    [InlineData("isOpen", "\"yes\"", "Is the kitchen open?: switch it on or off.")]
    [InlineData("most", "11", "Most of one thing: choose a number from 1 to 10.")]
    [InlineData("most", "2.5", "Most of one thing: write a whole number.")]
    [InlineData("most", "null", "Most of one thing: write a whole number.")]
    [InlineData("tip", "\"much\"", "Tip: write a number.")]
    [InlineData("thanks", "\"  \"", "What it says: this cannot be empty.")]
    [InlineData("thanks", "\"a text that is a good deal longer than forty letters\"", "What it says: write at most 40 characters.")]
    [InlineData("speed", "\"slow\"", "How fast?: choose one of the answers.")]
    [InlineData("wait", "10", "How long it takes: choose something from 30 seconds to 2 hours.")]
    [InlineData("menu", "\"soup\"", "On the menu: write a list of texts.")]
    [InlineData("kitchen", "\"9\"", "Where the kitchen hears it: that one is not there any more. Choose another one.")]
    [InlineData("notForThePanel", "8", "There is no setting called \"notForThePanel\" here.")]
    public void WhatDoesNotFitIsRefusedInWords(string name, string value, string expected)
    {
        Dictionary<string, JsonElement> given = new Dictionary<string, JsonElement> { ["isOpen"] = JsonElement.Parse("false"), [name] = JsonElement.Parse(value) };
        Assert.Equal(expected, Assert.Throws<SettingRefusedException>(() => Order.Check(given, picks)).Message);
        Assert.True(Now.IsOpen);
    }

    [Fact]
    public async Task WhatIsGoneFromDiscordMayStay()
    {
        await SaveAsync("""{ "kitchen": "77", "cooks": ["9"] }""");
        picks.Known.Clear();
        await SaveAsync("""{ "kitchen": "77", "cooks": ["9"], "most": 3 }""");
        Assert.Equal(("attic", 3), (Now.Kitchen!.Name, Now.Most));
        Assert.Equal("Cooks", Now.Cooks.Single().Name);
    }

    [Fact]
    public async Task WhatNoLongerFitsTheCodeIsLeftOut()
    {
        await File.WriteAllTextAsync(Path.Combine(bot.Folder, "own-settings.json"), """{ "order": { "most": "a lot", "menu": ["cake"], "isGone": 1 }, "somebody-else": { "a": 1 } }""");
        await using TestBot again = await TestBot.StartAsync(bot.Folder, (IServiceCollection services) => services.AddCommands<TestCommands>());
        Assert.Equal(5, again.Get<OrderSettings>().Most);
        Assert.Equal(["cake"], again.Get<OrderSettings>().Menu);
        await again.Get<OwnSettingsBook>().SaveAsync(again.Get<OwnSettingsBook>().Find("order")!, new Dictionary<string, JsonElement>(), CancellationToken.None);
        Assert.Equal("""{"order":{"menu":["cake"]},"somebody-else":{"a":1}}""", await KeptAsync());
    }

    [Fact]
    public async Task TheWordsAndThePausesOfTheBotAreSettingsToo()
    {
        Assert.Equal(["manners", "bot-words"], Book.All.Where((OwnSettings one) => one.Title is not null).Select((OwnSettings one) => one.Name));
        OwnSettings words = Book.Find("bot-words")!;
        Assert.Equal(typeof(BotWords).GetProperties().Length, words.All.Count);
        await Book.SaveAsync(words, words.Check(Given("""{ "mayIDoThis": "Mag ik dit doen?" }"""), picks), CancellationToken.None);
        Assert.Equal("Mag ik dit doen?", bot.Get<BotWords>().MayIDoThis);
        OwnSettings manners = Book.Find("manners")!;
        await Book.SaveAsync(manners, manners.Check(Given("""{ "pause": 40 }"""), picks), CancellationToken.None);
        Assert.Equal(TimeSpan.FromSeconds(40), bot.Get<Manners>().Pause);
    }

    [Fact]
    public void AMistakeInTheCodeShowsAtTheStart()
    {
        InvalidOperationException wrong = Assert.Throws<InvalidOperationException>(() => new OwnSettings(new SettingsSet(typeof(WrongSettings)), new WrongSettings(), new PretendSeal()));
        Assert.Contains("WrongSettings.When cannot be a setting. Use bool, a number", wrong.Message);
    }

    private static Dictionary<string, JsonElement> Given(string json)
    {
        return JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)!;
    }

    private Task SaveAsync(string json)
    {
        return Book.SaveAsync(Order, Order.Check(Given(json), picks), CancellationToken.None);
    }

    private async Task<string> KeptAsync()
    {
        JsonElement kept = JsonElement.Parse(await File.ReadAllTextAsync(Path.Combine(bot.Folder, "own-settings.json")));
        return JsonSerializer.Serialize(kept);
    }

    private sealed class WrongSettings
    {
        [Setting("When?")]
        public DateTime When { get; set; }
    }
}
