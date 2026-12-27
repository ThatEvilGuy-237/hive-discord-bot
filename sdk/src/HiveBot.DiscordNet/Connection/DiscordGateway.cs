using Discord;
using Discord.WebSocket;
using HiveBot.Diaries;
using Microsoft.Extensions.Logging;

namespace HiveBot.DiscordNet.Connection;

public sealed class DiscordGateway(
    DiscordAddress address,
    IEnumerable<IDiscordHandler> handlers,
    Diary diary,
    ILogger<DiscordGateway> log)
    : IChanges, IAsyncDisposable
{
    private static readonly TimeSpan[] Pauses = [TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(15), TimeSpan.FromSeconds(60)];

    private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
    private DiscordSocketClient? client;
    private CancellationTokenSource? trying;
    private bool isDisposed;

    public event Action? Changed;

    public DiscordState State { get; private set; } = new DiscordState(DiscordStatus.Off);

    public DiscordSocketClient? Client => State.Status is DiscordStatus.On or DiscordStatus.Away ? client : null;

    public async Task ConnectAsync(string token)
    {
        await gate.WaitAsync();
        try
        {
            await StopAsync();
            trying = new CancellationTokenSource();
            Change(DiscordStatus.Connecting);
            _ = KeepTryingAsync(token, trying.Token);
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task DisconnectAsync()
    {
        await gate.WaitAsync();
        try
        {
            await StopAsync();
            Change(DiscordStatus.Off);
        }
        finally
        {
            gate.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (isDisposed)
        {
            return;
        }

        isDisposed = true;
        await DisconnectAsync();
        gate.Dispose();
    }

    private static async Task PauseAsync(int tries, CancellationToken stop)
    {
        int pause = Math.Min(tries, Pauses.Length - 1);
        await Task.Delay(Pauses[pause], stop).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
    }

    private async Task KeepTryingAsync(string token, CancellationToken stop)
    {
        for (int tries = 0; !stop.IsCancellationRequested; tries += 1)
        {
            DiscordSocketClient fresh = Prepare();
            try
            {
                await fresh.LoginAsync(TokenType.Bot, token);
                await fresh.StartAsync();
                return;
            }
            catch (Exception problem)
            {
                await fresh.DisposeAsync();
                client = client == fresh ? null : client;
                if (stop.IsCancellationRequested || !await MayTryAgainAsync(problem))
                {
                    return;
                }
            }

            await PauseAsync(tries, stop);
        }
    }

    private DiscordSocketClient Prepare()
    {
        DiscordSocketClient fresh = new DiscordSocketClient(address.MakeSocketConfig());
        fresh.Log += WriteAsync;
        fresh.Ready += () => ReadyAsync(fresh);
        fresh.Connected += () => BackAsync(fresh);
        fresh.Disconnected += (Exception problem) => DisconnectedAsync(fresh, problem);
        foreach (IDiscordHandler handler in handlers)
        {
            handler.Attach(fresh);
        }

        client = fresh;
        return fresh;
    }

    private Task ReadyAsync(DiscordSocketClient ready)
    {
        if (ready != client)
        {
            return Task.CompletedTask;
        }

        bool isNew = State.Status != DiscordStatus.On;
        Change(DiscordStatus.On);
        _ = Task.Run(() => BeginAsync(ready, isNew));
        return Task.CompletedTask;
    }

    private async Task BeginAsync(DiscordSocketClient ready, bool isNew)
    {
        if (isNew)
        {
            await diary.WriteAsync(new DiaryEntry(DiaryKind.Connected, ready.CurrentUser.Username));
        }

        foreach (IDiscordHandler handler in handlers)
        {
            await handler.BeginAsync(ready);
        }
    }

    private Task BackAsync(DiscordSocketClient back)
    {
        if (back == client && State.Status == DiscordStatus.Away)
        {
            Change(back.CurrentUser is null ? DiscordStatus.Connecting : DiscordStatus.On);
        }

        return Task.CompletedTask;
    }

    private async Task DisconnectedAsync(DiscordSocketClient gone, Exception problem)
    {
        bool isStopping = trying is null || trying.IsCancellationRequested;
        if (gone != client || isStopping)
        {
            return;
        }

        bool mayTryAgain = await MayTryAgainAsync(problem);
        if (!mayTryAgain)
        {
            _ = Task.Run(gone.StopAsync);
        }
    }

    private async Task<bool> MayTryAgainAsync(Exception problem)
    {
        string? final = DiscordTroubles.FindFinalWord(problem);
        if (final is null)
        {
            Change(DiscordStatus.Away, DiscordTroubles.NoAnswer);
            return true;
        }

        Change(DiscordStatus.Refused, final);
        await diary.WriteAsync(new DiaryEntry(DiaryKind.WentWrong, final));
        return false;
    }

    private async Task StopAsync()
    {
        if (trying is not null)
        {
            await trying.CancelAsync();
        }

        if (client is null)
        {
            return;
        }

        DiscordSocketClient old = client;
        client = null;
        await old.StopAsync();
        await old.DisposeAsync();
    }

    private void Change(DiscordStatus status, string? problem = null)
    {
        State = new DiscordState(status, problem);
        Changed?.Invoke();
    }

    private Task WriteAsync(LogMessage line)
    {
        bool isTrouble = line.Severity is LogSeverity.Critical or LogSeverity.Error;
        LogLevel level = isTrouble ? LogLevel.Warning : LogLevel.Debug;
        log.Log(level, line.Exception, "{Source}: {Message}", line.Source, line.Message);
        return Task.CompletedTask;
    }
}
