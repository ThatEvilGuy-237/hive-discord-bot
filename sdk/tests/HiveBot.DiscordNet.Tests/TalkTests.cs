using HiveBot.Channels;
using HiveBot.DiscordNet.Rooms;
using HiveBot.DiscordNet.Tests.Stage;
using HiveBot.Hive;
using HiveBot.Ids;
using HiveBot.Storage;
using PretendDiscord.World;

namespace HiveBot.DiscordNet.Tests;

public sealed class TalkTests : IAsyncLifetime
{
    private DiscordStage stage = null!;

    private string Raven => $"<@{stage.Town.Bot.Id}>";

    public async Task InitializeAsync()
    {
        stage = await DiscordStage.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await stage.DisposeAsync();
    }

    [Fact]
    public async Task WhoNamesItGetsAnAnswerWithoutAPing()
    {
        await stage.UseAsync(stage.Kitchen, SpeakWay.WhenAsked, true);
        await stage.Town.SayAsync(stage.Mira, stage.Kitchen, $"<@{stage.Jeff.Id}> is late again <:sigh:123456>");
        Post asked = await stage.Town.SayAsync(stage.Jeff, stage.Kitchen, $"{Raven} am I <#{stage.Kitchen.Id}> late?", null, "clock.png");
        stage.Hive.NextSays("@everyone Only a little.");
        Post answer = Assert.Single(await stage.BotSaysAsync(1));
        Assert.Equal(("@everyone Only a little.", asked.Id, stage.Kitchen.Id), (answer.Content, answer.AnswerTo, answer.Room));
        Assert.Empty(answer.Mentions!.Parse!);
        Assert.False(answer.Mentions.RepliedUser);
        Assert.Equal(["raven hears Mira: @Jeff is late again :sigh:", "Jeff asks raven: am I #kitchen late? (picture: clock.png)"], stage.Hive.Happened);
        AgentAsk ask = stage.Hive.Asked.Single();
        Assert.Equal((stage.Kitchen.Id, "kitchen", PlaceKind.Channel), (ask.Message.Place.Id.Text, ask.Message.Place.Name, ask.Message.Place.Kind));
        Assert.Equal([$"server-{stage.Town.Servers[0].Id}"], ask.Message.Place.HeardBy);
        Assert.True(stage.Town.Typed > 0);
    }

    [Fact]
    public async Task WhomTheAgentNamesHearsIt()
    {
        await stage.UseAsync(stage.Kitchen, SpeakWay.WhenAsked);
        stage.Hive.NextSays("@jeff, just say \"I bring cola\". @Kofi's crisps are here. @everyone `@Jeff` mira@jeff.test @Nobody");
        await stage.Town.SayAsync(stage.Mira, stage.Kitchen, $"{Raven} <@{stage.Jeff.Id}> brings cola");
        Post answer = Assert.Single(await stage.BotSaysAsync(1));
        string expected = $"<@{stage.Jeff.Id}>, just say \"I bring cola\". <@{stage.Kofi.Id}>'s crisps are here. @everyone `@Jeff` mira@jeff.test @Nobody";
        Assert.Equal(expected, answer.Content);
        Assert.Equal([stage.Jeff.Id, stage.Kofi.Id], answer.Mentions!.Users);
        Assert.Empty(answer.Mentions.Parse!);
        Assert.Equal("Mira asks raven: @Jeff brings cola", stage.Hive.Happened.Single());
    }

    [Fact]
    public async Task ANameThatTwoPeopleHaveCallsNobody()
    {
        Member other = new Member("3000000000000000009", "Jeff");
        stage.Town.Servers[0].Members.Add(other);
        await stage.UseAsync(stage.Kitchen, SpeakWay.WhenAsked);
        await stage.Town.SayAsync(stage.Jeff, stage.Kitchen, "hi");
        await stage.Town.SayAsync(other, stage.Kitchen, "hi too");
        stage.Hive.NextSays("@Jeff is.");
        await stage.Town.SayAsync(stage.Mira, stage.Kitchen, $"{Raven} who is late?");
        Post answer = Assert.Single(await stage.BotSaysAsync(1));
        Assert.Equal("@Jeff is.", answer.Content);
        Assert.Empty(answer.Mentions!.Users ?? []);
    }

    [Fact]
    public async Task AnAnswerToTheBotIsForTheBot()
    {
        await stage.UseAsync(stage.Kitchen, SpeakWay.WhenAsked);
        await stage.Town.SayAsync(stage.Mira, stage.Kitchen, $"{Raven} hi");
        Post first = Assert.Single(await stage.BotSaysAsync(1));
        await stage.Town.SayAsync(stage.Jeff, stage.Kitchen, "nice one", first.Id);
        await stage.BotSaysAsync(2);
        Post line = await stage.Town.SayAsync(stage.Mira, stage.Kitchen, "I like owls");
        await stage.Town.SayAsync(stage.Jeff, stage.Kitchen, $"{Raven} what does she like?", line.Id);
        await stage.BotSaysAsync(3);
        await stage.Town.SayAsync(stage.Jeff, stage.Kitchen, Raven);
        await stage.BotSaysAsync(4);
        Assert.Equal(["Mira asks raven: hi", "Jeff asks raven: nice one", "Jeff asks raven: (to Mira: \"I like owls\") what does she like?", "Jeff asks raven: (calls you)"], stage.Hive.Happened);
    }

    [Fact]
    public async Task AThreadBelongsToItsChannelAndAClosedChannelKeepsToItself()
    {
        Room snacks = stage.RoomCalled("snacks");
        Room planning = stage.RoomCalled("planning");
        await stage.UseAsync(stage.Kitchen, SpeakWay.WhenAsked);
        await stage.UseAsync(planning, SpeakWay.WhenAsked);
        await stage.Town.SayAsync(stage.Mira, snacks, $"{Raven} crisps?");
        await stage.BotSaysAsync(1);
        await stage.Town.SayAsync(stage.Mira, planning, $"{Raven} a surprise for Jeff?");
        await stage.BotSaysAsync(2);
        AgentAsk[] asked = [.. stage.Hive.Asked];
        Assert.Equal((snacks.Id, stage.Kitchen.Id, PlaceKind.Thread), (asked[0].Message.Place.Id.Text, asked[0].Message.Place.Parent?.Text, asked[0].Message.Place.Kind));
        Assert.Equal([$"server-{stage.Town.Servers[0].Id}"], asked[0].Message.Place.HeardBy);
        Assert.Equal([$"channel-{planning.Id}"], asked[1].Message.Place.HeardBy);
        Assert.Equal([snacks.Id, planning.Id], (await stage.BotSaysAsync(2)).Select((Post post) => post.Room));
    }

    [Fact]
    public async Task APrivateMessageNeedsNoName()
    {
        Room alone = new Room("6000000000000000001", string.Empty, Room.Private);
        await stage.Town.SayAsync(stage.Mira, alone, "are you there?");
        await Task.Delay(150);
        await stage.UseAsync(new Room(PlaceId.PrivateTalks.Text, "Private messages", Room.Private), SpeakWay.WhenAsked);
        await stage.Town.SayAsync(stage.Mira, alone, "and now?");
        Post answer = Assert.Single(await stage.BotSaysAsync(1));
        Assert.Equal(alone.Id, answer.Room);
        AgentAsk ask = stage.Hive.Asked.Single();
        Assert.Equal(("and now?", "Mira", true), (ask.Message.Text, ask.Message.From.Name, ask.Message.Place.IsPrivate));
    }

    [Fact]
    public async Task ALongAnswerComesInPieces()
    {
        await stage.UseAsync(stage.Kitchen, SpeakWay.WhenAsked);
        stage.Hive.NextSays(string.Join("\n\n", Enumerable.Repeat(new string('a', 900), 5)));
        Post asked = await stage.Town.SayAsync(stage.Mira, stage.Kitchen, $"{Raven} tell me everything");
        IReadOnlyList<Post> pieces = await stage.BotSaysAsync(3);
        Assert.Equal([asked.Id, null, null], pieces.Select((Post post) => post.AnswerTo));
        Assert.All(pieces, (Post post) => Assert.True(post.Content.Length <= 2000));
    }

    [Fact]
    public async Task EveryAgentCanHaveItsOwnFace()
    {
        AgentWebhooks webhooks = stage.Get<AgentWebhooks>();
        webhooks.IsOn = true;
        stage.Get<KnownAgents>().Replace(await stage.Hive.ListAgentsAsync(CancellationToken.None), new Uri("https://hive.test/api"));
        await stage.Get<PictureStore>().SaveAsync("raven", Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg=="), CancellationToken.None);
        await stage.UseAsync(stage.Kitchen, SpeakWay.WhenAsked);
        stage.Hive.NextSays("@Mira hello");
        await stage.Town.SayAsync(stage.Mira, stage.RoomCalled("snacks"), $"{Raven} hi");
        Post first = Assert.Single(await stage.BotSaysAsync(1));
        Assert.Equal($"<@{stage.Mira.Id}> hello", first.Content);
        Assert.Equal([stage.Mira.Id], first.Mentions!.Users);
        Hook face = Assert.Single(stage.Town.Hooks);
        Assert.Equal(("Old raven", true, stage.Kitchen.Id), (face.Name, face.HasPicture, face.Room));
        Assert.Equal((face.Id, stage.RoomCalled("snacks").Id), (first.Author, first.Room));
        await stage.Town.SayAsync(stage.Jeff, stage.RoomCalled("snacks"), "well said", first.Id);
        await stage.BotSaysAsync(2);
        stage.Get<PictureStore>().Remove("raven");
        await stage.Town.SayAsync(stage.Jeff, stage.Kitchen, $"{Raven} hi");
        await stage.BotSaysAsync(3);
        Assert.False(Assert.Single(stage.Town.Hooks).HasPicture);
        stage.Town.RemoveHook(face.Id);
        await stage.Town.SayAsync(stage.Jeff, stage.Kitchen, $"{Raven} still there?");
        Assert.Equal(stage.Town.Bot.Id, (await stage.BotSaysAsync(4))[3].Author);
    }

    [Fact]
    public async Task WithoutTheRightForAFaceTheBotSpeaksItself()
    {
        stage.Get<AgentWebhooks>().IsOn = true;
        stage.Town.AllowsHooks = false;
        await stage.UseAsync(stage.Kitchen, SpeakWay.WhenAsked);
        await stage.Town.SayAsync(stage.Mira, stage.Kitchen, $"{Raven} hi");
        Assert.Equal(stage.Town.Bot.Id, Assert.Single(await stage.BotSaysAsync(1)).Author);
    }

    [Fact]
    public async Task WhereItMayNotWriteTheDiarySaysSo()
    {
        await stage.UseAsync(stage.Kitchen, SpeakWay.WhenAsked);
        stage.Town.RefusesPosts = stage.Kitchen.Id;
        await stage.Town.SayAsync(stage.Mira, stage.Kitchen, $"{Raven} hi");
        await stage.UntilAsync(() => stage.Get<HiveBot.Diaries.Diary>().All.Any((HiveBot.Diaries.DiaryEntry entry) => entry.Text.Contains("may not write", StringComparison.Ordinal)));
    }
}
