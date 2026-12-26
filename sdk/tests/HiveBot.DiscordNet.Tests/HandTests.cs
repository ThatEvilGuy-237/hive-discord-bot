using System.Text.Json.Nodes;
using HiveBot.Channels;
using HiveBot.DiscordNet.Tests.Stage;
using HiveBot.Questions;
using PretendDiscord.World;

namespace HiveBot.DiscordNet.Tests;

public sealed class HandTests : IAsyncLifetime
{
    private DiscordStage stage = null!;

    private Place Kitchen => new Place(stage.Kitchen.Id, "kitchen", PlaceKind.Channel);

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
        stage.Hive.NextAsks(Kitchen, new Person(stage.Mira.Id, "Mira"), stage.Time.GetUtcNow(), "May I do this?\n**Bring to party**\nThing: crisps");
        Post question = await AskAsync();
        Assert.Equal(["Yes, do it", "No"], question.Buttons.Select(((string Label, string Name) one) => one.Label));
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
        Person mira = new Person(stage.Mira.Id, "Mira");
        stage.Hive.NextAsks(Kitchen, mira, stage.Time.GetUtcNow(), "Which size?", "Small", "Large");
        Post question = await AskAsync();
        Assert.Equal(["Small", "Large", "Something else"], question.Buttons.Select(((string Label, string Name) one) => one.Label));
        stage.Hive.NextAsks(Kitchen, mira, stage.Time.GetUtcNow(), "What for?", []);
        await stage.Town.PressAsync(stage.Mira, stage.Kitchen, question, "Large");
        Post next = (await stage.BotSaysAsync(2))[1];
        Assert.Equal("Which size?\n-# Mira: Large", question.Content);
        Assert.Equal(["Answer"], next.Buttons.Select(((string Label, string Name) one) => one.Label));

        await stage.Town.PressAsync(stage.Mira, stage.Kitchen, next, "Answer");
        await stage.UntilAsync(() => stage.Town.Calls.Any((JsonObject call) => (int?)call["type"] == 9));
        JsonNode form = stage.Town.Calls.First((JsonObject call) => (int?)call["type"] == 9)["data"]!;
        Assert.Equal("What for?", (string?)form["title"]);
        await stage.Town.FillInAsync(stage.Mira, stage.Kitchen, (string)form["custom_id"]!, "words", " for the film ");
        await stage.BotSaysAsync(3);
        Assert.Equal("What for?\n-# Mira: for the film", next.Content);
        Assert.Equal(["Mira says Large", "Mira says for the film"], stage.Hive.Happened.TakeLast(2));
    }

    [Fact]
    public async Task CommandsAreSentOnceAndAnswerWhereTheyWereAsked()
    {
        Assert.Equal(1, stage.Town.CommandsSent);
        JsonNode order = stage.Town.Commands.First((JsonNode? one) => (string)one!["name"]! == "order")!;
        Assert.Equal(["what", "how-many", "size", "warm"], order["options"]!.AsArray().Select((JsonNode? one) => (string)one!["name"]!));
        await stage.Town.CommandAsync(stage.Mira, stage.Kitchen, "order", ("what", 3, "soup"), ("how-many", 4, 2));
        Assert.Equal((false, "Mira: 2 Large soup"), ((await stage.BotSaysAsync(1))[0].IsHidden, (await stage.BotSaysAsync(1))[0].Content));
        await stage.Town.CommandAsync(stage.Mira, stage.Kitchen, "about");
        Post about = (await stage.BotSaysAsync(2))[1];
        Assert.True(about.IsHidden);
        Assert.Contains("raven", about.Content);
        stage.Hive.NextSays("Worms.");
        await stage.Town.CommandAsync(stage.Jeff, stage.Kitchen, "ask", ("question", 3, "what do ravens eat?"));
        Assert.Equal("Worms.", (await stage.BotSaysAsync(3))[2].Content);
        await stage.Line.HangUpAsync();
        await stage.ConnectAsync();
        await Task.Delay(100);
        Assert.Equal(1, stage.Town.CommandsSent);
    }

    [Fact]
    public async Task ASlowCommandSaysThatItThinks()
    {
        stage.Hive.Hold = new TaskCompletionSource();
        await stage.Town.CommandAsync(stage.Jeff, stage.Kitchen, "ask", ("question", 3, "think hard"));
        await stage.UntilAsync(() => stage.Town.Calls.Any((JsonObject call) => (int?)call["type"] == 5));
        stage.Hive.Hold.SetResult();
        Assert.Equal("Kraa.", Assert.Single(await stage.BotSaysAsync(1)).Content);
    }

    private async Task<Post> AskAsync()
    {
        await stage.Town.SayAsync(stage.Mira, stage.Kitchen, $"<@{stage.Town.Bot.Id}> put crisps on the list");
        return Assert.Single(await stage.BotSaysAsync(1));
    }
}
