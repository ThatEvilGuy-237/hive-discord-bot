using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using HiveBot.DiscordNet.Connection;
using HiveBot.Host.Entrance;
using HiveBot.Host.Panel;
using HiveBot.Host.Panel.Settings;
using HiveBot.Host.Panel.Start;
using HiveBot.Tests.Stage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PretendDiscord;

namespace HiveBot.Host.Tests.Stage;

public sealed class PanelStage : IAsyncDisposable
{
    public const string Password = "a long enough password";

    private static readonly JsonSerializerOptions Json = CreateJson();

    private readonly PretendServer discord;
    private readonly TestFolder folder = new TestFolder();
    private HiveBotApp app = null!;

    private PanelStage(PretendServer discord, PretendHiveServer hive)
    {
        this.discord = discord;
        Hive = hive;
    }

    public Town Town => discord.Town;

    public PretendHiveServer Hive { get; }

    public string Folder => folder.FullName;

    public string Panel => Path.Combine(Folder, "panel");

    public HttpClient Client { get; private set; } = null!;

    public static async Task<PanelStage> StartAsync(bool isSetUp = true)
    {
        PanelStage stage = new PanelStage(await PretendServer.StartAsync(MadeUpTown.Build()), await PretendHiveServer.StartAsync());
        await stage.BeginAsync();
        if (isSetUp)
        {
            await stage.DoAsync(HttpMethod.Post, "api/start", new FirstPassword(stage.Get<StartCode>().Text, Password));
        }

        return stage;
    }

    public TService Get<TService>() where TService : notnull
    {
        return app.Services.GetRequiredService<TService>();
    }

    public async Task RestartAsync()
    {
        await app.DisposeAsync();
        await BeginAsync();
        await DoAsync(HttpMethod.Post, "api/sign-in", new PasswordBody(Password));
    }

    public HttpClient Visit()
    {
        HttpClient client = new HttpClient();
        client.BaseAddress = new Uri(app.Address);
        return client;
    }

    public Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, object? body = null, HttpClient? visitor = null)
    {
        HttpRequestMessage request = new HttpRequestMessage(method, path);
        request.Content = body is null ? null : JsonContent.Create(body, body.GetType(), null, Json);
        return (visitor ?? Client).SendAsync(request);
    }

    public async Task DoAsync(HttpMethod method, string path, object? body = null)
    {
        await CheckAsync(await SendAsync(method, path, body));
    }

    public async Task<TView> AskAsync<TView>(HttpMethod method, string path, object? body = null)
    {
        HttpResponseMessage answer = await SendAsync(method, path, body);
        await CheckAsync(answer);
        return (await answer.Content.ReadFromJsonAsync<TView>(Json))!;
    }

    public Task<TView> ReadAsync<TView>(string path)
    {
        return AskAsync<TView>(HttpMethod.Get, path);
    }

    public async Task<TView> ReadUntilAsync<TView>(string path, Predicate<TView> isRight)
    {
        for (int tries = 0; tries < 400; tries += 1)
        {
            TView view = await ReadAsync<TView>(path);
            if (isRight(view))
            {
                return view;
            }

            await Task.Delay(20);
        }

        throw new TimeoutException($"{path} never said so.");
    }

    public async Task<string> RefusedAsync(HttpMethod method, string path, object? body = null, HttpClient? visitor = null, HttpStatusCode expected = HttpStatusCode.BadRequest)
    {
        HttpResponseMessage answer = await SendAsync(method, path, body, visitor);
        string text = await answer.Content.ReadAsStringAsync();
        Assert.True(answer.StatusCode == expected, $"{answer.StatusCode}: {text}");
        return text.Length == 0 ? string.Empty : JsonSerializer.Deserialize<ProblemCard>(text, Json)!.Title;
    }

    public Task ConnectToTheHiveAsync()
    {
        return DoAsync(HttpMethod.Put, "api/settings/hive", new HiveBody(Hive.Address, PretendHiveServer.Key));
    }

    public async Task ConnectAsync()
    {
        await ConnectToTheHiveAsync();
        await DoAsync(HttpMethod.Put, "api/settings/discord", new TokenBody(Town.Token));
        await UntilConnectedAsync();
    }

    public Task UntilConnectedAsync()
    {
        return UntilAsync(() => Get<DiscordGateway>().State.Status == DiscordStatus.On);
    }

    public static async Task UntilAsync(Func<bool> isTrue)
    {
        for (int tries = 0; !isTrue(); tries += 1)
        {
            Assert.True(tries < 600, "This did not happen.");
            await Task.Delay(10);
        }
    }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await app.DisposeAsync();
        await discord.DisposeAsync();
        await Hive.DisposeAsync();
        await folder.DisposeAsync();
    }

    private static JsonSerializerOptions CreateJson()
    {
        JsonSerializerOptions options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        PanelServices.SetJson(options);
        return options;
    }

    private static async Task CheckAsync(HttpResponseMessage answer)
    {
        Assert.True(answer.IsSuccessStatusCode, $"{answer.StatusCode}: {await answer.Content.ReadAsStringAsync()}");
    }

    private async Task BeginAsync()
    {
        HiveBotBuilder builder = HiveBotBuilder.Create(["--Http", "http://127.0.0.1:0", "--Data", Folder, "--Panel", Panel, "--DiscordApi", discord.Api.AbsoluteUri, "--DiscordLive", discord.Live]);
        builder.Services.AddLogging((ILoggingBuilder log) => log.ClearProviders());
        builder.AddTools<PartyTools>();
        builder.AddCommands<TestCommands>();
        app = builder.Build();
        await app.StartAsync();
        Client = Visit();
    }
}
