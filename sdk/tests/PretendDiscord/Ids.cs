namespace PretendDiscord;

public static class Ids
{
    private static long last = (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - 1420070400000L) << 22;

    public static string Next()
    {
        return Interlocked.Add(ref last, 1 << 12).ToString();
    }
}
