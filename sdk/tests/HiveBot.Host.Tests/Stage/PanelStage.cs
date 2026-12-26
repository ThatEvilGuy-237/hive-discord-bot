using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using HiveBot.DiscordNet.Lines;
using HiveBot.Host.Entrance;
using HiveBot.Tests.Stage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PretendDiscord;

namespace HiveBot.Host.Tests.Stage;

public sealed class PanelStage : IAsyncDisposable
{
    public const string Password = "a long enough password";

    private readonly string folder = Directory.CreateTempSubdirectory("hive-bot-panel-").FullName;
    private readonly PretendServer discord;
    private readonly PretendHiveServer hive;
    private HiveBotApp app = null!;

    private PanelStage(PretendServer discord, PretendHiveServer hive)
    {
        this.discord = discord;
        this.hive = hive;
    }

    public Town Town => discord.Town;

    public PretendHiveServer Hive => hive;

    public string Folder => folder;

    public HttpClient Client { get; private set; } = null!;

    public static async Task<PanelStage> StartAsync(bool isSetUp = true)
    {
        PanelStage stage = new PanelStage(await PretendServer.StartAsync(MadeUpTown.Build()), await PretendHiveServer.StartAsync());
        await stage.BeginAsync();
        if (isSetUp)
        {
            await stage.PostAsync("api/start", new JsonObject { ["code"] = stage.Get<StartCode>().Text, ["password"] = Password });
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
    }

    public HttpClient Visit()
    {
        return new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { BaseAddress = new Uri(app.Address) };
    }

    public async Task<JsonNode> GetAsync(string path)
    {
        return await ReadAsync(await Client.GetAsync(path));
    }

    public async Task<JsonNode> PutAsync(string path, JsonNode body)
    {
        return await ReadAsync(await Client.PutAsJsonAsync(path, body));
    }

    public async Task<JsonNode> PostAsync(string path, JsonNode body)
    {
        return await ReadAsync(await Client.PostAsJsonAsync(path, body));
    }

    public async Task<JsonNode> DeleteAsync(string path)
    {
        return await ReadAsync(await Client.DeleteAsync(path));
    }

    public async Task<string> RefusedAsync(Task<HttpResponseMessage> call, HttpStatusCode expected = HttpStatusCode.BadRequest)
    {
        HttpResponseMessage answer = await call;
        string text = await answer.Content.ReadAsStringAsync();
        Assert.True(answer.StatusCode == expected, $"{answer.StatusCode}: {text}");
        return text.Length == 0 ? string.Empty : (string?)JsonNode.Parse(text)!["title"] ?? string.Empty;
    }

    public async Task ConnectAsync()
    {
        await PutAsync("api/settings/hive", new JsonObject { ["address"] = hive.Address, ["key"] = PretendHiveServer.Key });
        await PutAsync("api/settings/discord", new JsonObject { ["token"] = Town.Token });
        await UntilAsync(() => Get<DiscordLine>().State.Status == DiscordStatus.On);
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
        await hive.DisposeAsync();
        Directory.Delete(folder, true);
    }

    private static async Task<JsonNode> ReadAsync(HttpResponseMessage answer)
    {
        string text = await answer.Content.ReadAsStringAsync();
        Assert.True(answer.IsSuccessStatusCode, $"{answer.StatusCode}: {text}");
        return text.Length == 0 ? new JsonObject() : JsonNode.Parse(text)!;
    }

    private async Task BeginAsync()
    {
        HiveBotBuilder builder = HiveBotBuilder.Create(["--Http", "http://127.0.0.1:0", "--Data", folder, "--DiscordApi", discord.Api.AbsoluteUri, "--DiscordLive", discord.Live]);
        builder.Services.AddLogging((ILoggingBuilder log) => log.ClearProviders());
        builder.AddTools<PartyTools>();
        builder.AddCommands<TestCommands>();
        app = builder.Build();
        await app.StartAsync();
        Client = Visit();
    }
}
