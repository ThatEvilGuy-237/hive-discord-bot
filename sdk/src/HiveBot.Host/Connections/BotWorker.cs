using HiveBot.Channels;
using HiveBot.Commands;
using HiveBot.Diaries;
using HiveBot.DiscordNet.Lines;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Host.Entrance;
using HiveBot.Host.Live;
using HiveBot.Host.Look;
using HiveBot.Host.Settings;
using HiveBot.Questions;
using HiveBot.Settings;
using HiveBot.Speaking;
using HiveBot.Tools;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace HiveBot.Host.Connections;

public sealed class BotWorker(
    IServiceProvider all,
    SettingsBook settings,
    OwnFaces faces,
    BotConnections connections,
    DiscordLine discord,
    ChannelBook channels,
    CommandRuleBook rules,
    ToolSwitches switches,
    OwnSettingsBook own,
    Diary diary,
    QuestionBook questions,
    DeskRoom desks,
    LookBook look,
    LiveLine live,
    PasswordDoor door,
    StartCode code,
    HostSettings host,
    IServer server,
    ILogger<BotWorker> log) : IHostedLifecycleService
{
    private int pickedUp;

    public async Task StartingAsync(CancellationToken stop)
    {
        await all.OpenBooksAsync(stop);
        await settings.OpenAsync(stop);
        await look.OpenAsync(stop);
        await faces.OpenAsync(stop);
        foreach (OpenQuestion old in questions.All.Where((OpenQuestion one) => one.Place.Kind == PlaceKind.Practice).ToList())
        {
            await questions.RemoveAsync(old, stop);
        }

        diary.Changed += () => live.Tell(LiveLine.Home);
        channels.Changed += () => live.Tell(LiveLine.Home);
        rules.Changed += () => live.Tell(LiveLine.Home);
        switches.Changed += () => live.Tell(LiveLine.Home);
        own.Changed += () => live.Tell(LiveLine.Home);
        look.Changed += () => live.Tell(LiveLine.Look);
        discord.Changed += SeeDiscord;
    }

    public Task StartAsync(CancellationToken stop)
    {
        return Task.CompletedTask;
    }

    public Task StartedAsync(CancellationToken stop)
    {
        _ = Task.Run(OpenAsync, CancellationToken.None);
        string? address = host.Site ?? server.Features.Get<IServerAddressesFeature>()?.Addresses.FirstOrDefault();
        if (door.HasPassword)
        {
            log.LogInformation("The bot is on. Its panel: {Address}", address);
        }
        else
        {
            log.LogInformation("The bot is new. Open this link to set it up: {Address}/start#{Code}", address, code.Text);
        }

        return Task.CompletedTask;
    }

    public Task StoppingAsync(CancellationToken stop)
    {
        return desks.CloseAsync();
    }

    public Task StopAsync(CancellationToken stop)
    {
        return discord.HangUpAsync();
    }

    public Task StoppedAsync(CancellationToken stop)
    {
        return Task.CompletedTask;
    }

    private async Task OpenAsync()
    {
        try
        {
            await connections.OpenAsync(CancellationToken.None);
        }
        catch (Exception problem)
        {
            log.LogError(problem, "The bot could not connect. Open the panel and look at the settings.");
        }
    }

    private void SeeDiscord()
    {
        live.Tell(LiveLine.Home);
        if (discord.State.Status == DiscordStatus.On && Interlocked.Exchange(ref pickedUp, 1) == 0)
        {
            desks.PickUp();
        }
    }
}
