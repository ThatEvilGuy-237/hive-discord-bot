namespace HiveBot.Speaking;

public sealed class NoTyping : IDisposable
{
    public static NoTyping Instance { get; } = new NoTyping();

    public void Dispose()
    {
    }
}
