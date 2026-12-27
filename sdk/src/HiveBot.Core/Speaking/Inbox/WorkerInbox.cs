using System.Threading.Channels;

namespace HiveBot.Speaking.Inbox;

public sealed class WorkerInbox(TimeProvider time)
{
    private readonly Channel<InboxItem> notes = Channel.CreateUnbounded<InboxItem>();

    public bool Put(InboxItem note)
    {
        return notes.Writer.TryWrite(note);
    }

    public InboxItem? TakeNext()
    {
        return notes.Reader.TryRead(out InboxItem? note) ? note : null;
    }

    public async Task WaitAsync(DateTimeOffset? until, CancellationToken stop)
    {
        TimeSpan left = until is null ? Timeout.InfiniteTimeSpan : until.Value - time.GetUtcNow();
        bool isOver = until is not null && left <= TimeSpan.Zero;
        if (isOver)
        {
            return;
        }

        using CancellationTokenSource clock = new CancellationTokenSource(left, time);
        using CancellationTokenSource either = CancellationTokenSource.CreateLinkedTokenSource(stop, clock.Token);
        try
        {
            await notes.Reader.WaitToReadAsync(either.Token);
        }
        catch (OperationCanceledException)
        {
        }
    }
}
