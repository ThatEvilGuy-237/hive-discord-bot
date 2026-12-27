using HiveBot.Channels;
using HiveBot.Commands;
using HiveBot.DiscordNet.Tests.Stage;
using HiveBot.Ids;
using PretendDiscord.Payloads;
using PretendDiscord.World;

namespace HiveBot.DiscordNet.Tests;

public sealed class InteractionTests : IAsyncLifetime
{
    private const int Text = 3;
    private const int WholeNumber = 4;
    private const int ItThinks = 5;
    private const int AForm = 9;
    private const ulong MayManageTheServer = 32;
    private const string Hosts = "4000000000000000001";

    private DiscordStage stage = null!;

    private Place Kitchen => new Place(new PlaceId(stage.Kitchen.Id), "kitchen", PlaceKind.Channel);

    public async Task InitializeAsync()
    {
        stage = await DiscordStage.StartAsync();
        await stage.UseAsync(stage.Kitchen, SpeakWay.WhenAsked);
    }

    public async Task DisposeAsync()
    {
        await stage.DisposeAsync();
    }

    [Fact]
    public async Task AYesIsAButton()
    {
        stage.Hive.NextAsks(Kitchen, new Person(new PersonId(stage.Mira.Id), "Mira"), stage.Time.GetUtcNow(), "May I do this?\n**Bring to party**\nThing: crisps");
        Post question = await AskAsync();
        Assert.Equal(["Yes, do it", "No"], question.Buttons.Select((Button button) => button.Label));
        await stage.Town.PressAsync(stage.Jeff, stage.Kitchen, question, "Yes, do it");
        Post refusal = (await stage.BotSaysAsync(2))[1];
        Assert.Equal((true, "Only Mira or somebody who looks after this server can answer this."), (refusal.IsHidden, refusal.Content));
        stage.Hive.NextSays("It is on the list.");
        await stage.Town.PressAsync(stage.Mira, stage.Kitchen, question, "Yes, do it");
        Post answer = (await stage.BotSaysAsync(3))[2];
        Assert.Equal("It is on the list.", answer.Content);
        Assert.Equal("May I do this?\n**Bring to party**\nThing: crisps\n-# Mira said yes.", question.Content);
        Assert.Empty(question.Buttons);
        Assert.Equal("Mira says yes", stage.Hive.Happened[^1]);
    }

    [Fact]
    public async Task AQuestionWithChoicesTakesOneOrOwnWords()
    {
        Person mira = new Person(new PersonId(stage.Mira.Id), "Mira");
        stage.Hive.NextAsks(Kitchen, mira, stage.Time.GetUtcNow(), "Which size?", "Small", "Large");
        Post question = await AskAsync();
        Assert.Equal(["Small", "Large", "Something else"], question.Buttons.Select((Button button) => button.Label));
        stage.Hive.NextAsks(Kitchen, mira, stage.Time.GetUtcNow(), "What for?", []);
        await stage.Town.PressAsync(stage.Mira, stage.Kitchen, question, "Large");
        Post next = (await stage.BotSaysAsync(2))[1];
        Assert.Equal("Which size?\n-# Mira: Large", question.Content);
        Assert.Equal(["Answer"], next.Buttons.Select((Button button) => button.Label));

        await stage.Town.PressAsync(stage.Mira, stage.Kitchen, next, "Answer");
        await stage.UntilAsync(() => stage.Town.CallAnswers.Any((CallAnswerPayload answer) => answer.Type == AForm));
        CallAnswerDataPayload form = stage.Town.CallAnswers.First((CallAnswerPayload answer) => answer.Type == AForm).Data!;
        Assert.Equal("What for?", form.Title);
        await stage.Town.FillInAsync(stage.Mira, stage.Kitchen, form.CustomId!, "words", " for the film ");
        await stage.BotSaysAsync(3);
        Assert.Equal("What for?\n-# Mira: for the film", next.Content);
        Assert.Equal(["Mira says Large", "Mira says for the film"], stage.Hive.Happened.TakeLast(2));
    }

    [Fact]
    public async Task CommandsAreSentOnceAndAnswerWhereTheyWereAsked()
    {
        Assert.Equal(1, stage.Town.CommandsSent);
        CommandPayload order = stage.Town.Commands.First((CommandPayload command) => command.Name == "order");
        Assert.Equal(["what", "how-many", "size", "warm"], order.Options!.Select((OptionPayload option) => option.Name));
        await stage.Town.CommandAsync(stage.Mira, stage.Kitchen, "order", new OptionPayload("what", Text, "soup"), new OptionPayload("how-many", WholeNumber, 2));
        Assert.Equal((false, "Mira: 2 Large soup"), ((await stage.BotSaysAsync(1))[0].IsHidden, (await stage.BotSaysAsync(1))[0].Content));
        await stage.Town.CommandAsync(stage.Mira, stage.Kitchen, "about");
        Post about = (await stage.BotSaysAsync(2))[1];
        Assert.True(about.IsHidden);
        Assert.Contains("raven", about.Content);
        stage.Hive.NextSays("Worms.");
        await stage.Town.CommandAsync(stage.Jeff, stage.Kitchen, "ask", new OptionPayload("question", Text, "what do ravens eat?"));
        Assert.Equal("Worms.", (await stage.BotSaysAsync(3))[2].Content);
        await stage.Gateway.DisconnectAsync();
        await stage.ConnectAsync();
        await Task.Delay(100);
        Assert.Equal(1, stage.Town.CommandsSent);
    }

    [Fact]
    public async Task ACommandThatIsSwitchedOffLeavesDiscordAtOnce()
    {
        CommandRuleStore rules = stage.Get<CommandRuleStore>();
        await rules.SaveAsync(new CommandRule("order") with { IsOn = false }, CancellationToken.None);
        await stage.UntilAsync(() => stage.Town.CommandsSent == 2);
        Assert.DoesNotContain(stage.Town.Commands, (CommandPayload command) => command.Name == "order");
        await rules.SaveAsync(new CommandRule("order"), CancellationToken.None);
        await stage.UntilAsync(() => stage.Town.CommandsSent == 3);
        Assert.Contains(stage.Town.Commands, (CommandPayload command) => command.Name == "order");
    }

    [Fact]
    public async Task ACommandForSomePeopleKnowsThem()
    {
        Assert.Equal(MayManageTheServer, stage.Town.Commands.First((CommandPayload command) => command.Name == "close").DefaultMemberPermissions);
        Assert.Null(stage.Town.Commands.First((CommandPayload command) => command.Name == "order").DefaultMemberPermissions);
        await stage.Town.CommandAsync(stage.Jeff, stage.Kitchen, "close");
        Post refusal = (await stage.BotSaysAsync(1))[0];
        Assert.Equal((true, "Only somebody who looks after this server can use this."), (refusal.IsHidden, refusal.Content));
        await stage.Town.CommandAsync(stage.Mira, stage.Kitchen, "close");
        Assert.Equal("The kitchen is closed.", (await stage.BotSaysAsync(2))[1].Content);
        await stage.Get<CommandRuleStore>().SaveAsync(new CommandRule("close") with { Who = WhoMayUse.OneRole, Role = new Role(new RoleId(Hosts), "Hosts") }, CancellationToken.None);
        await stage.Town.CommandAsync(stage.Kofi, stage.Kitchen, "close");
        Assert.Equal("The kitchen is closed.", (await stage.BotSaysAsync(3))[2].Content);
    }

    [Fact]
    public async Task ASlowCommandSaysThatItThinks()
    {
        stage.Hive.Hold = new TaskCompletionSource();
        await stage.Town.CommandAsync(stage.Jeff, stage.Kitchen, "ask", new OptionPayload("question", Text, "think hard"));
        await stage.UntilAsync(() => stage.Town.CallAnswers.Any((CallAnswerPayload answer) => answer.Type == ItThinks));
        stage.Hive.Hold.SetResult();
        Assert.Equal("Kraa.", Assert.Single(await stage.BotSaysAsync(1)).Content);
    }

    private async Task<Post> AskAsync()
    {
        await stage.Town.SayAsync(stage.Mira, stage.Kitchen, $"<@{stage.Town.Bot.Id}> put crisps on the list");
        return Assert.Single(await stage.BotSaysAsync(1));
    }
}
