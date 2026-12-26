using Microsoft.AspNetCore.Mvc;
using PretendDiscord.Payloads;

namespace PretendDiscord;

public sealed class PretendServer : IAsyncDisposable
{
    private readonly WebApplication app;

    private PretendServer(WebApplication app, Town town)
    {
        this.app = app;
        Town = town;
    }

    public Town Town { get; }

    public Uri Api => new Uri($"{app.Urls.First()}/api/v10/");

    public string Live => app.Urls.First().Replace("http://", "ws://", StringComparison.Ordinal) + "/live";

    public static async Task<PretendServer> StartAsync(Town town, string address = "http://127.0.0.1:0")
    {
        WebApplicationBuilder builder = WebApplication.CreateSlimBuilder(["--applicationName", typeof(PretendServer).Assembly.GetName().Name!]);
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls(address);
        builder.Services.AddSingleton(town);
        builder.Services.AddControllers().AddJsonOptions((JsonOptions json) => Wording.Apply(json.JsonSerializerOptions));
        WebApplication app = builder.Build();
        app.UseWebSockets();
        app.MapControllers();
        await app.StartAsync();
        return new PretendServer(app, town);
    }

    public Task WaitAsync()
    {
        return app.WaitForShutdownAsync();
    }

    public async ValueTask DisposeAsync()
    {
        Town.Wire.Cut();
        await app.StopAsync();
        await app.DisposeAsync();
    }
}
