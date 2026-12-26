using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using HiveBot.Channels;
using HiveBot.DiscordNet.Lines;
using HiveBot.Host.Connections;
using HiveBot.Host.Tests.Stage;
using PretendDiscord.World;

namespace HiveBot.Host.Tests;

public sealed class PanelTests
{
    private const string Kitchen = "5000000000000000002";
    private const string OnePixel = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==";

    [Fact]
    public async Task TheHiveIsAskedBeforeItsKeyIsKeptAndNobodyCanReadTheKey()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        string refusal = await stage.RefusedAsync(stage.Client.PutAsJsonAsync("api/settings/hive", new JsonObject { ["address"] = stage.Hive.Address, ["key"] = "hive_wrong" }));
        Assert.Contains("does not know this key", refusal);
        Assert.Contains("did not answer", await stage.RefusedAsync(stage.Client.PutAsJsonAsync("api/settings/hive", new JsonObject { ["address"] = "http://127.0.0.1:9", ["key"] = "hive_x" })));
        JsonNode settings = await stage.PutAsync("api/settings/hive", new JsonObject { ["address"] = stage.Hive.Address, ["key"] = PretendHiveServer.Key });
        Assert.True((bool)settings["hive"]!["isOn"]!);
        Assert.Equal(stage.Hive.Address, (string?)settings["hiveAddress"]);
        string file = Path.Combine(stage.Folder, "settings.json");
        Assert.DoesNotContain(PretendHiveServer.Key, await File.ReadAllTextAsync(file));
        Assert.DoesNotContain(PretendHiveServer.Key, settings.ToJsonString());
        if (!OperatingSystem.IsWindows())
        {
            Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite, File.GetUnixFileMode(file));
        }

        JsonNode agents = await stage.GetAsync("api/agents");
        Assert.Equal(["Old raven", "Mine"], agents["agents"]!.AsArray().Select((JsonNode? one) => (string)one!["displayName"]!));
        Assert.Contains("only answers them", (string?)agents["agents"]![1]!["problem"]);
        Assert.Equal(["bring_to_party", "show_party_list"], agents["tools"]!.AsArray().Select((JsonNode? one) => (string)one!["name"]!).Order());
    }

    [Fact]
    public async Task AChannelGetsAnAgentAndTheTalkBegins()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        Assert.Contains("does not know this token", await stage.RefusedAsync(stage.Client.PutAsJsonAsync("api/settings/discord", new JsonObject { ["token"] = "wrong" })));
        await stage.ConnectAsync();
        JsonNode channels = await stage.GetAsync("api/channels");
        Assert.Equal(["kitchen", "film-night", "planning"], channels["servers"]![0]!["channels"]!.AsArray().Select((JsonNode? one) => (string)one!["name"]!));
        Assert.Contains("does not see this channel", await stage.RefusedAsync(stage.Client.PutAsJsonAsync("api/channels/99", Channel("raven", "always"))));
        JsonNode saved = await stage.PutAsync($"api/channels/{Kitchen}", Channel("raven", "something-to-add"));
        Assert.Equal(("kitchen", "The Night Shift", true), ((string)saved["name"]!, (string)saved["serverName"]!, (bool)saved["listensAlong"]!));

        Member mira = stage.Town.Servers[0].Members[0];
        await stage.Town.SayAsync(mira, stage.Town.Servers[0].Rooms.First((Room one) => one.Id == Kitchen), $"<@{stage.Town.Bot.Id}> hi");
        await PanelStage.UntilAsync(() => stage.Town.Posts.Any((Post one) => one.Content == "Kraa."));
        JsonNode home = await HomeAsync(stage, (JsonNode one) => (int)one["today"]!["answered"]! == 1);
        Assert.Equal(("on", "Raven", 1), ((string)home["discord"]!["status"]!, (string)home["discord"]!["name"]!, (int)home["discord"]!["servers"]!));
        JsonNode entry = home["diary"]![0]!;
        Assert.Equal(("answered", "Kraa.", "Mira", "Old raven", "#kitchen"), ((string)entry["kind"]!, (string)entry["text"]!, (string)entry["person"]!, (string)entry["agent"]!, (string)entry["placeName"]!));
        Assert.StartsWith("https://hive.test/c/shift/runs/", (string)entry["page"]!);
        Assert.Equal(["kitchen"], home["agents"]![0]!["channels"]!.AsArray().Select((JsonNode? one) => (string)one!));

        await stage.RestartAsync();
        await stage.PostAsync("api/sign-in", new JsonObject { ["password"] = PanelStage.Password });
        await PanelStage.UntilAsync(() => stage.Get<DiscordLine>().State.Status == DiscordStatus.On);
        home = await stage.GetAsync("api/home");
        Assert.Equal((1, 1), (home["channels"]!.AsArray().Count, (int)home["today"]!["answered"]!));
        await stage.Get<ChannelBook>().SaveAsync(new ChannelSettings("99", "old-attic", "raven", SpeakWay.Always), CancellationToken.None);
        home = await stage.GetAsync("api/home");
        Assert.Equal([false, true], home["channels"]!.AsArray().Select((JsonNode? one) => (bool)one!["isGone"]!));
        await stage.DeleteAsync("api/channels/99");
        await stage.DeleteAsync($"api/channels/{Kitchen}");
        await stage.DeleteAsync("api/settings/discord");
        home = await stage.GetAsync("api/home");
        Assert.Equal(("off", 0), ((string)home["discord"]!["status"]!, home["channels"]!.AsArray().Count));
    }

    [Fact]
    public async Task ASwitchThatWasOffCanBeSwitchedOnWithoutTheTokenAgain()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        stage.Town.ReadsMessages = false;
        stage.Town.Wire.RefusesWith = 4014;
        JsonNode settings = await stage.PutAsync("api/settings/discord", new JsonObject { ["token"] = stage.Town.Token });
        Assert.False((bool)settings["bot"]!["readsMessages"]!);
        await PanelStage.UntilAsync(() => stage.Get<DiscordLine>().State.Status == DiscordStatus.Refused);
        Assert.Contains("Message Content Intent", (string)(await stage.GetAsync("api/home"))["discord"]!["problem"]!);
        stage.Town.ReadsMessages = true;
        stage.Town.Wire.RefusesWith = null;
        settings = await stage.PostAsync("api/settings/discord/again", new JsonObject());
        Assert.True((bool)settings["bot"]!["readsMessages"]!);
        await PanelStage.UntilAsync(() => stage.Get<DiscordLine>().State.Status == DiscordStatus.On);
    }

    [Fact]
    public async Task AnAgentIsMadeAndGetsAFace()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        await stage.ConnectAsync();
        JsonNode made = await stage.PostAsync("api/agents", new JsonObject { ["displayName"] = "Quiz master", ["instructions"] = "You run a quiz.", ["remembers"] = "personal", ["knowsPeople"] = true, ["face"] = "owl" });
        Assert.Equal(("quiz-master", "Quiz master"), ((string)made["name"]!, (string)made["displayName"]!));
        Assert.Contains(stage.Hive.Asked, (string one) => one.StartsWith("POST /api/v1/agents {", StringComparison.Ordinal) && one.Contains("\"remembers\":\"personal\"", StringComparison.Ordinal));
        Assert.Contains(stage.Hive.Asked, (string one) => one.Contains("\"face\":\"owl\"", StringComparison.Ordinal));
        Assert.Equal(3, (await stage.GetAsync("api/agents"))["agents"]!.AsArray().Count);
        for (int number = 0; number < 2; number += 1)
        {
            HttpResponseMessage fromTheHive = await stage.Client.GetAsync("api/agents/raven/picture");
            Assert.Equal("image/jpeg", fromTheHive.Content.Headers.ContentType?.MediaType);
        }

        Assert.Single(stage.Hive.Asked, (string one) => one.EndsWith("/agents/raven/picture", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.NotFound, (await stage.Client.GetAsync("api/agents/quiz-master/picture")).StatusCode);
        Assert.Contains("PNG", await stage.RefusedAsync(PictureAsync(stage, [1, 2, 3])));
        Assert.Equal(HttpStatusCode.NoContent, (await PictureAsync(stage, Convert.FromBase64String(OnePixel))).StatusCode);
        Assert.Equal("image/png", (await stage.Client.GetAsync("api/agents/quiz-master/picture")).Content.Headers.ContentType?.MediaType);
        Assert.NotNull((await stage.GetAsync("api/agents"))["agents"]![2]!["picture"]);
        await stage.DeleteAsync("api/agents/quiz-master/picture");
        Assert.Null((await stage.GetAsync("api/agents"))["agents"]![2]!["picture"]);
    }

    [Fact]
    public async Task TheOwnerSaysWhoMayAnswerAndHowTheBotLooks()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        await stage.ConnectAsync();
        Assert.Equal("Choose the role first.", await stage.RefusedAsync(stage.Client.PutAsJsonAsync("api/settings/answers", new JsonObject { ["who"] = "one-role" })));
        JsonNode settings = await stage.PutAsync("api/settings/answers", new JsonObject { ["who"] = "one-role", ["role"] = "4000000000000000001" });
        Assert.Equal(("one-role", "Hosts"), ((string)settings["answers"]!["who"]!, (string)settings["answers"]!["roleName"]!));
        Assert.True((bool)(await stage.PutAsync("api/settings/faces", new JsonObject { ["ownFaces"] = true }))["ownFaces"]!);
        await stage.PutAsync("api/settings/name", new JsonObject { ["name"] = "The Raven" });
        Assert.Contains(stage.Town.Calls, (JsonObject call) => (string?)call["username"] == "The Raven");
        await stage.RefusedAsync(stage.Client.PutAsJsonAsync("api/settings/name", new JsonObject { ["name"] = "x" }));
    }

    [Fact]
    public async Task InThePracticeRoomEverythingWorksWithoutDiscord()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        await stage.PutAsync("api/settings/hive", new JsonObject { ["address"] = stage.Hive.Address, ["key"] = PretendHiveServer.Key });
        Assert.Equal("Choose an agent first.", await stage.RefusedAsync(stage.Client.PostAsJsonAsync("api/practice/lines", Words("Mira", "hi", true))));
        await stage.PutAsync("api/practice", new JsonObject { ["agent"] = "raven", ["way"] = "when-asked" });
        await stage.PostAsync("api/practice/lines", Words("Mira", "what a day", false));
        await stage.PostAsync("api/practice/lines", Words("Jeff", "raven?", true));
        JsonNode view = await PracticeAsync(stage, 3);
        Assert.Equal(["Mira: what a day", "Jeff: raven?", "raven: Kraa."], view["lines"]!.AsArray().Select((JsonNode? one) => $"{one!["name"]}: {one["text"]}"));
        Assert.Contains(stage.Hive.Asked, (string one) => one.StartsWith("POST /api/v1/agents/raven/channels/practice/lines", StringComparison.Ordinal));
        Assert.Contains(stage.Hive.Asked, (string one) => one.Contains("\"channel\":\"practice\"", StringComparison.Ordinal) && one.Contains("bring_to_party", StringComparison.Ordinal));
        await stage.PostAsync("api/practice/lines", Words("Kofi", "/order what:tea how-many:2", false));
        view = await PracticeAsync(stage, 5);
        Assert.Equal(("/order", "Kofi: 2 Large tea"), ((string)view["lines"]![4]!["name"]!, (string)view["lines"]![4]!["text"]!));
        view = await stage.DeleteAsync("api/practice");
        Assert.Empty(view["lines"]!.AsArray());
        Assert.Contains("DELETE /api/v1/agents/raven/people/practice-mira", stage.Hive.Asked);
    }

    [Fact]
    public async Task NewsArrivesByItself()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        await stage.PutAsync("api/settings/hive", new JsonObject { ["address"] = stage.Hive.Address, ["key"] = PretendHiveServer.Key });
        using StreamReader news = new StreamReader(await stage.Client.GetStreamAsync("api/live"));
        Assert.Equal("event: news", await news.ReadLineAsync());
        Assert.Equal("data: still", await news.ReadLineAsync());
        await stage.PutAsync("api/practice", new JsonObject { ["agent"] = "raven", ["way"] = "always" });
        await news.ReadLineAsync();
        Assert.Equal("event: news", await news.ReadLineAsync());
        Assert.Equal("data: practice", await news.ReadLineAsync());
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

    private static JsonObject Channel(string agent, string way)
    {
        return new JsonObject { ["agent"] = agent, ["way"] = way, ["listensAlong"] = false, ["isOn"] = true };
    }

    private static JsonObject Words(string person, string text, bool isForTheAgent)
    {
        return new JsonObject { ["person"] = person, ["text"] = text, ["isForTheAgent"] = isForTheAgent };
    }

    private static Task<HttpResponseMessage> PictureAsync(PanelStage stage, byte[] picture)
    {
        ByteArrayContent content = new ByteArrayContent(picture);
        content.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        return stage.Client.PutAsync("api/agents/quiz-master/picture", content);
    }

    private static async Task<JsonNode> HomeAsync(PanelStage stage, Func<JsonNode, bool> isRight)
    {
        for (int tries = 0; tries < 200; tries += 1)
        {
            JsonNode home = await stage.GetAsync("api/home");
            if (isRight(home))
            {
                return home;
            }

            await Task.Delay(20);
        }

        throw new TimeoutException("The home page never said so.");
    }

    private static async Task<JsonNode> PracticeAsync(PanelStage stage, int lines)
    {
        for (int tries = 0; tries < 300; tries += 1)
        {
            JsonNode view = await stage.GetAsync("api/practice");
            if (view["lines"]!.AsArray().Count >= lines && !(bool)view["isTyping"]!)
            {
                return view;
            }

            await Task.Delay(20);
        }

        throw new TimeoutException("Nobody said anything.");
    }
}
