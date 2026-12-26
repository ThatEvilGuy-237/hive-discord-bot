using HiveBot.Host;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Connections;

namespace HiveBot;

public sealed class HiveBotApp(WebApplication app, HostSettings settings) : IAsyncDisposable
{
    public IServiceProvider Services => app.Services;

    public string Address => app.Urls.First();

    public async Task RunAsync()
    {
        using FolderHold? folder = FolderHold.Take(settings.Data);
        if (folder is null)
        {
            GiveUp($"Your bot runs already, on the folder {settings.Data}. Stop it there first. A second bot needs its own folder and address: ./start.sh --Data data-2 --Http http://127.0.0.1:8300");
            return;
        }

        try
        {
            await app.RunAsync();
        }
        catch (IOException problem) when (problem.InnerException is AddressInUseException)
        {
            GiveUp($"Another program uses {settings.Http} already. Give your bot another address: ./start.sh --Http http://127.0.0.1:8300");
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

    private static void GiveUp(string why)
    {
        Console.Error.WriteLine(why);
        Environment.ExitCode = 1;
    }
}
