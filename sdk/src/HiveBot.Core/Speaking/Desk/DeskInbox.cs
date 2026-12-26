using System.Threading.Channels;

namespace HiveBot.Speaking.Desk;

public sealed class DeskInbox(TimeProvider time)
{
    private readonly Channel<DeskNote> notes = Channel.CreateUnbounded<DeskNote>();

    public bool Put(DeskNote note)
    {
        return notes.Writer.TryWrite(note);
    }

    public DeskNote? TakeNext()
    {
        return notes.Reader.TryRead(out DeskNote? note) ? note : null;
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
