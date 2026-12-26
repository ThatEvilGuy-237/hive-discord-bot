using Discord;
using Discord.WebSocket;
using HiveBot.Diaries;
using Microsoft.Extensions.Logging;

namespace HiveBot.DiscordNet.Lines;

public sealed class DiscordLine(WhereDiscordIs where, IEnumerable<IOnDiscord> hands, Diary diary, ILogger<DiscordLine> log) : IChanges, IAsyncDisposable
{
    private static readonly TimeSpan[] Pauses = [TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(15), TimeSpan.FromSeconds(60)];

    private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
    private DiscordSocketClient? client;
    private CancellationTokenSource? trying;
    private bool isDisposed;

    public event Action? Changed;

    public DiscordState State { get; private set; } = new DiscordState(DiscordStatus.Off);

    public DiscordSocketClient? Client => State.Status is DiscordStatus.On or DiscordStatus.Away ? client : null;

    public async Task UseAsync(string token)
    {
        await gate.WaitAsync();
        try
        {
            await StopAsync();
            trying = new CancellationTokenSource();
            Become(DiscordStatus.Connecting);
            _ = ConnectAsync(token, trying.Token);
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task HangUpAsync()
    {
        await gate.WaitAsync();
        try
        {
            await StopAsync();
            Become(DiscordStatus.Off);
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
        await HangUpAsync();
        gate.Dispose();
    }

    private async Task ConnectAsync(string token, CancellationToken stop)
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

            await Task.Delay(Pauses[Math.Min(tries, Pauses.Length - 1)], stop).ContinueWith((Task _) => { }, TaskScheduler.Default);
        }
    }

    private DiscordSocketClient Prepare()
    {
        DiscordSocketClient fresh = new DiscordSocketClient(where.ForTheLine());
        fresh.Log += WriteAsync;
        fresh.Ready += () => ReadyAsync(fresh);
        fresh.Connected += () => BackAsync(fresh);
        fresh.Disconnected += (Exception problem) => DisconnectedAsync(fresh, problem);
        foreach (IOnDiscord hand in hands)
        {
            hand.Attach(fresh);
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
        Become(DiscordStatus.On);
        _ = Task.Run(async () =>
        {
            if (isNew)
            {
                await diary.WriteAsync(new DiaryEntry(DiaryKind.Connected, ready.CurrentUser.Username));
            }

            foreach (IOnDiscord hand in hands)
            {
                await hand.BeginAsync(ready);
            }
        });
        return Task.CompletedTask;
    }

    private Task BackAsync(DiscordSocketClient back)
    {
        if (back == client && State.Status == DiscordStatus.Away)
        {
            Become(back.CurrentUser is null ? DiscordStatus.Connecting : DiscordStatus.On);
        }

        return Task.CompletedTask;
    }

    private async Task DisconnectedAsync(DiscordSocketClient gone, Exception problem)
    {
        if (gone == client && trying is { IsCancellationRequested: false } && !await MayTryAgainAsync(problem))
        {
            _ = Task.Run(gone.StopAsync);
        }
    }

    private async Task<bool> MayTryAgainAsync(Exception problem)
    {
        if (DiscordTroubles.FinalWordOf(problem) is not string final)
        {
            Become(DiscordStatus.Away, DiscordTroubles.NoAnswer);
            return true;
        }

        Become(DiscordStatus.Refused, final);
        await diary.WriteAsync(new DiaryEntry(DiaryKind.WentWrong, final));
        return false;
    }

    private async Task StopAsync()
    {
        if (trying is not null)
        {
            await trying.CancelAsync();
        }

        if (client is DiscordSocketClient old)
        {
            client = null;
            await old.StopAsync();
            await old.DisposeAsync();
        }
    }

    private void Become(DiscordStatus status, string? problem = null)
    {
        State = new DiscordState(status, problem);
        Changed?.Invoke();
    }

    private Task WriteAsync(LogMessage line)
    {
        LogLevel level = line.Severity is LogSeverity.Critical or LogSeverity.Error ? LogLevel.Warning : LogLevel.Debug;
        log.Log(level, line.Exception, "{Source}: {Message}", line.Source, line.Message);
        return Task.CompletedTask;
    }
}
