using Microsoft.AspNetCore.Builder;

namespace HiveBot;

public sealed class HiveBotApp(WebApplication app) : IAsyncDisposable
{
    public IServiceProvider Services => app.Services;

    public string Address => app.Urls.First();

    public Task RunAsync()
    {
        return app.RunAsync();
    }

    public Task StartAsync()
    {
        return app.StartAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await app.StopAsync();
        await app.DisposeAsync();
    }
}
