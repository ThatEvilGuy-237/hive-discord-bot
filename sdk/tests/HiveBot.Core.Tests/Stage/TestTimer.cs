namespace HiveBot.Tests.Stage;

internal sealed class TestTimer(TestTime time, Action ring) : ITimer
{
    private DateTimeOffset? due;

    public bool Change(TimeSpan dueTime, TimeSpan period)
    {
        due = dueTime == Timeout.InfiniteTimeSpan ? null : time.GetUtcNow() + dueTime;
        return true;
    }

    public bool IsDue(DateTimeOffset now)
    {
        return due <= now;
    }

    public void Ring()
    {
        due = null;
        ring();
    }

    public void Dispose()
    {
        time.Forget(this);
    }

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }
}
