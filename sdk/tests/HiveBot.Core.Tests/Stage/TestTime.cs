namespace HiveBot.Tests.Stage;

public sealed class TestTime : TimeProvider
{
    private readonly Lock gate = new Lock();
    private readonly List<TestTimer> timers = [];
    private DateTimeOffset now = new DateTimeOffset(2026, 12, 26, 20, 0, 0, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow()
    {
        lock (gate)
        {
            return now;
        }
    }

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        TestTimer timer = new TestTimer(this, () => callback(state));
        timer.Change(dueTime, period);
        lock (gate)
        {
            timers.Add(timer);
        }

        return timer;
    }

    public void Pass(TimeSpan time)
    {
        List<TestTimer> due;
        lock (gate)
        {
            now += time;
            due = [.. timers.Where((TestTimer timer) => timer.IsDue(now))];
        }

        foreach (TestTimer timer in due)
        {
            timer.Ring();
        }
    }

    internal void Forget(TestTimer timer)
    {
        lock (gate)
        {
            timers.Remove(timer);
        }
    }
}
