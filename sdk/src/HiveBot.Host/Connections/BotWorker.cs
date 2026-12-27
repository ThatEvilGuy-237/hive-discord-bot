using HiveBot.DiscordNet.Connection;
using HiveBot.Speaking;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace HiveBot.Host.Connections;

public sealed class BotWorker(
    HiveConnection hive,
    DiscordConnection discord,
    DiscordGateway gateway,
    PlaceWorkers workers,
    ILogger<BotWorker> log) : BackgroundService
{
    public override async Task StopAsync(CancellationToken stop)
    {
        await workers.CloseAsync();
        await gateway.DisconnectAsync();
        await base.StopAsync(stop);
    }

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        try
        {
            await hive.ConnectWithSavedKeyAsync(stop);
            await discord.ConnectWithSavedTokenAsync(stop);
        }
        catch (Exception problem) when (!stop.IsCancellationRequested)
        {
            log.LogError(problem, "The bot could not connect. Open the panel and look at the settings.");
        }
    }
}
