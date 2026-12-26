using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Connections;

namespace HiveBot;

public sealed class HiveBotApp(WebApplication app, string wantedAddress) : IAsyncDisposable
{
    public IServiceProvider Services => app.Services;

    public string Address => app.Urls.First();

    public async Task RunAsync()
    {
        try
        {
            await app.RunAsync();
        }
        catch (IOException problem) when (problem.InnerException is AddressInUseException)
        {
            Console.Error.WriteLine($"Something uses {wantedAddress} already. Does your bot run in another window? Stop it there, or give this one another address: ./start.sh --Http http://127.0.0.1:8300");
            Environment.ExitCode = 1;
        }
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
