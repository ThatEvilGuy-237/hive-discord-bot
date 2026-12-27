using HiveBot.Host;
using HiveBot.Host.Entrance;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Connections;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace HiveBot;

public sealed class HiveBotApp(WebApplication app, HostSettings settings) : IAsyncDisposable
{
    private const string AnotherAddress = "http://127.0.0.1:8300";

    public IServiceProvider Services => app.Services;

    public string Address => app.Urls.First();

    public async Task RunAsync()
    {
        using FolderLock? folder = FolderLock.Take(settings.Data);
        if (folder is null)
        {
            GiveUp($"Your bot runs already, on the folder {settings.Data}. Stop it there first. "
                + $"A second bot needs its own folder and address: ./start.sh --Data data-2 --Http {AnotherAddress}");
            return;
        }

        try
        {
            await StartAsync();
            await app.WaitForShutdownAsync();
        }
        catch (IOException problem) when (problem.InnerException is AddressInUseException)
        {
            GiveUp($"Another program uses {settings.Http} already. Give your bot another address: ./start.sh --Http {AnotherAddress}");
        }
        finally
        {
            await app.DisposeAsync();
        }
    }

    public async Task StartAsync()
    {
        await Services.LoadStoresAsync(CancellationToken.None);
        await app.StartAsync();
        TellWhereThePanelIs();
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

    private void TellWhereThePanelIs()
    {
        string address = settings.Site ?? Address;
        PasswordSignIn signIn = Services.GetRequiredService<PasswordSignIn>();
        if (signIn.HasPassword)
        {
            app.Logger.LogInformation("The bot is on. Its panel: {Address}", address);
            return;
        }

        StartCode code = Services.GetRequiredService<StartCode>();
        app.Logger.LogInformation("The bot is new. Open this link to set it up: {Address}/start#{Code}", address, code.Text);
    }
}
