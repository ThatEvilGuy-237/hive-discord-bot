using System.Net;
using System.Net.Http.Headers;
using HiveBot.Channels;
using HiveBot.Diaries;
using HiveBot.DiscordNet.Connection;
using HiveBot.DiscordNet.Servers;
using HiveBot.Hive;
using HiveBot.Host.Connections;
using HiveBot.Host.Panel.Agents;
using HiveBot.Host.Panel.Channels;
using HiveBot.Host.Panel.Home;
using HiveBot.Host.Panel.Settings;
using HiveBot.Host.Tests.Stage;
using HiveBot.Ids;
using HiveBot.Questions;
using PretendDiscord.World;

namespace HiveBot.Host.Tests;

public sealed class PanelTests
{
    private static readonly PlaceId Kitchen = new PlaceId("5000000000000000002");
    private static readonly RoleId Hosts = new RoleId("4000000000000000001");
    private const string OnePixel = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==";

    [Fact]
    public async Task TheHiveIsAskedBeforeItsKeyIsKeptAndNobodyCanReadTheKey()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        Assert.Contains("does not know this key", await stage.RefusedAsync(HttpMethod.Put, "api/settings/hive", new HiveBody(stage.Hive.Address, "hive_wrong")));
        Assert.Contains("did not answer", await stage.RefusedAsync(HttpMethod.Put, "api/settings/hive", new HiveBody("http://127.0.0.1:9", "hive_x")));
        SettingsView settings = await stage.AskAsync<SettingsView>(HttpMethod.Put, "api/settings/hive", new HiveBody(stage.Hive.Address, PretendHiveServer.Key));
        Assert.True(settings.Hive.IsOn);
        Assert.Equal(stage.Hive.Address, settings.HiveAddress);
        string file = Path.Combine(stage.Folder, "settings.json");
        Assert.DoesNotContain(PretendHiveServer.Key, await File.ReadAllTextAsync(file));
        Assert.DoesNotContain(PretendHiveServer.Key, await stage.Client.GetStringAsync("api/settings"));
        if (!OperatingSystem.IsWindows())
        {
            Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite, File.GetUnixFileMode(file));
        }

        AgentsView view = await stage.ReadAsync<AgentsView>("api/agents");
        Assert.Equal(["Old raven", "Mine"], view.Agents.Select((AgentCard agent) => agent.DisplayName));
        Assert.Contains("only answers them", view.Agents[1].Problem);
    }

    [Fact]
    public async Task AChannelGetsAnAgentAndTheTalkBegins()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        Assert.Contains("does not know this token", await stage.RefusedAsync(HttpMethod.Put, "api/settings/discord", new TokenBody("wrong")));
        await stage.ConnectAsync();
        ChannelsView view = await stage.ReadAsync<ChannelsView>("api/channels");
        Assert.Equal(["kitchen", "film-night", "planning"], view.Servers[0].Channels.Select((ChannelCard channel) => channel.Name));
        Assert.Contains("does not see this channel", await stage.RefusedAsync(HttpMethod.Put, "api/channels/99", new ChannelBody("raven", SpeakWay.Always, false, true)));
        ChannelView saved = await stage.AskAsync<ChannelView>(HttpMethod.Put, $"api/channels/{Kitchen}", new ChannelBody("raven", SpeakWay.SomethingToAdd, false, true));
        Assert.Equal(new ChannelView(Kitchen, "kitchen", "The Night Shift", new AgentId("raven"), SpeakWay.SomethingToAdd, true, true, false, false), saved);

        await stage.Town.SayAsync(stage.Town.Servers[0].Members[0], stage.Town.FindRoom(Kitchen.Text), $"<@{stage.Town.Bot.Id}> hi");
        await PanelStage.UntilAsync(() => stage.Town.Posts.Any((Post post) => post.Content == "Kraa."));
        HomeView home = await stage.ReadUntilAsync("api/home", (HomeView view) => view.Today.Answered == 1);
        Assert.Equal(DiscordStatus.On, home.Discord.Status);
        Assert.Equal("Raven", home.Discord.Name);
        DiaryView entry = home.Diary[0];
        Assert.Equal(new DiaryView(entry.Number, entry.At, DiaryKind.Answered, "Kraa.", Kitchen, "#kitchen", "Old raven", "Mira", 1, entry.Page), entry);
        Assert.StartsWith("https://hive.test/c/shift/runs/", entry.Page);
        Assert.Equal([new AgentChannel("kitchen", false)], home.Agents[0].Channels);

        await stage.RestartAsync();
        await stage.UntilConnectedAsync();
        await stage.Get<ChannelStore>().SaveAsync(new ChannelSettings(new PlaceId("99"), "old-attic", new AgentId("raven"), SpeakWay.Always), CancellationToken.None);
        home = await stage.ReadAsync<HomeView>("api/home");
        Assert.Equal(1, home.Today.Answered);
        Assert.Equal([false, true], home.Channels.Select((ChannelView channel) => channel.IsGone));
        await stage.DoAsync(HttpMethod.Delete, "api/channels/99");
        await stage.DoAsync(HttpMethod.Delete, $"api/channels/{Kitchen}");
        await stage.DoAsync(HttpMethod.Delete, "api/settings/discord");
        home = await stage.ReadAsync<HomeView>("api/home");
        Assert.Equal(DiscordStatus.Off, home.Discord.Status);
        Assert.Empty(home.Channels);
    }

    [Fact]
    public async Task ASwitchThatWasOffCanBeSwitchedOnWithoutTheTokenAgain()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        stage.Town.ReadsMessages = false;
        stage.Town.Wire.RefusesWith = 4014;
        SettingsView settings = await stage.AskAsync<SettingsView>(HttpMethod.Put, "api/settings/discord", new TokenBody(stage.Town.Token));
        Assert.False(settings.Bot!.ReadsMessages);
        HomeView home = await stage.ReadUntilAsync("api/home", (HomeView view) => view.Discord.Status == DiscordStatus.Refused);
        Assert.Contains("Message Content Intent", home.Discord.Problem);
        stage.Town.ReadsMessages = true;
        stage.Town.Wire.RefusesWith = null;
        settings = await stage.AskAsync<SettingsView>(HttpMethod.Post, "api/settings/discord/again");
        Assert.True(settings.Bot!.ReadsMessages);
        await stage.UntilConnectedAsync();
    }

    [Fact]
    public async Task AnAgentIsMadeAndGetsAFace()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        await stage.ConnectToTheHiveAsync();
        AgentCard made = await stage.AskAsync<AgentCard>(HttpMethod.Post, "api/agents", new NewAgentBody("Quiz master", "You run a quiz.", WayToRemember.Personal, true, false, "owl"));
        Assert.Equal("quiz-master", made.Name);
        string wish = Assert.Single(stage.Hive.Asked, (string text) => text.StartsWith("POST /api/v1/agents {", StringComparison.Ordinal));
        Assert.Contains("\"remembers\":\"personal\"", wish);
        Assert.Contains("\"face\":\"owl\"", wish);

        Assert.Equal(HttpStatusCode.NotFound, (await stage.Client.GetAsync("api/agents/quiz-master/picture")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, await DressAsync(stage, [1, 2, 3]));
        Assert.Equal(HttpStatusCode.NoContent, await DressAsync(stage, Convert.FromBase64String(OnePixel)));
        Assert.Equal("image/png", await PictureKindAsync(stage, "quiz-master"));
        Assert.StartsWith("own-", await PictureMarkAsync(stage));
        await stage.DoAsync(HttpMethod.Delete, "api/agents/quiz-master/picture");
        Assert.Null(await PictureMarkAsync(stage));
        Assert.Equal("image/jpeg", await PictureKindAsync(stage, "raven"));
        Assert.Equal("image/jpeg", await PictureKindAsync(stage, "raven"));
        Assert.Single(stage.Hive.Asked, (string text) => text.EndsWith("/agents/raven/picture", StringComparison.Ordinal));
    }

    [Fact]
    public async Task TheOwnerSaysWhoMayAnswerAndHowTheBotLooks()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        await stage.ConnectAsync();
        Assert.Equal("Choose the role first.", await stage.RefusedAsync(HttpMethod.Put, "api/settings/answers", new AnswersBody(WhoAnswers.OneRole, null)));
        SettingsView settings = await stage.AskAsync<SettingsView>(HttpMethod.Put, "api/settings/answers", new AnswersBody(WhoAnswers.OneRole, Hosts));
        Assert.Equal(new AnswerRule(WhoAnswers.OneRole, Hosts, "Hosts"), settings.Answers);
        Assert.Equal(settings.Answers, stage.Get<AnswerReceiver>().Rule);
        Assert.True((await stage.AskAsync<SettingsView>(HttpMethod.Put, "api/settings/faces", new FacesBody(true))).OwnFaces);
        await stage.DoAsync(HttpMethod.Put, "api/settings/name", new NameBody("The Raven"));
        Assert.Equal(["The Raven"], stage.Town.Names);
        await stage.RefusedAsync(HttpMethod.Put, "api/settings/name", new NameBody("x"));
    }

    [Fact]
    public async Task NewsArrivesByItself()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        await stage.ConnectToTheHiveAsync();
        using StreamReader news = new StreamReader(await stage.Client.GetStreamAsync("api/live"));
        Assert.Equal("event: news", await news.ReadLineAsync());
        Assert.Equal("data: still-here", await news.ReadLineAsync());
        await stage.DoAsync(HttpMethod.Put, $"api/channels/{PlaceId.PrivateTalks}", new ChannelBody("raven", SpeakWay.WhenAsked, false, true));
        await news.ReadLineAsync();
        Assert.Equal("event: news", await news.ReadLineAsync());
        Assert.Equal("data: home", await news.ReadLineAsync());
    }

    [Theory]
    [InlineData("thehive.example", "https://thehive.example/api")]
    [InlineData(" https://thehive.example/ ", "https://thehive.example/api")]
    [InlineData("https://thehive.example/api/", "https://thehive.example/api")]
    [InlineData("https://thehive.example/c/shop/agents", "https://thehive.example/api")]
    [InlineData("localhost:8222", "http://localhost:8222/api")]
    [InlineData("http://127.0.0.1:8222", "http://127.0.0.1:8222/api")]
    public void AnAddressMayBeTypedTheShortWay(string typed, string expected)
    {
        Assert.Equal(expected, HiveAddress.Read(typed).AbsoluteUri);
    }

    private static async Task<HttpStatusCode> DressAsync(PanelStage stage, byte[] picture)
    {
        ByteArrayContent content = new ByteArrayContent(picture);
        content.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        return (await stage.Client.PutAsync("api/agents/quiz-master/picture", content)).StatusCode;
    }

    private static async Task<string?> PictureKindAsync(PanelStage stage, string agent)
    {
        return (await stage.Client.GetAsync($"api/agents/{agent}/picture")).Content.Headers.ContentType?.MediaType;
    }

    private static async Task<string?> PictureMarkAsync(PanelStage stage)
    {
        AgentsView view = await stage.ReadAsync<AgentsView>("api/agents");
        return view.Agents.Single((AgentCard agent) => agent.Name == "quiz-master").Picture;
    }
}
