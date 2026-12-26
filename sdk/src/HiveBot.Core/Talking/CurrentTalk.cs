namespace HiveBot.Talking;

public sealed class CurrentTalk
{
    private Talk? talk;

    public Talk Talk => talk ?? throw new InvalidOperationException("Nobody talks here. A Talk only exists while a tool or a command works.");

    public void Set(Talk now)
    {
        talk = now;
    }
}
