using HiveBot.Settings;

namespace HiveBot.Tests.Stage;

public sealed class PretendSeal : ISeal
{
    public string Close(string secret)
    {
        return Turn(secret);
    }

    public string? Open(string? closed)
    {
        return closed is null ? null : Turn(closed);
    }

    private static string Turn(string text)
    {
        return new string([.. text.Reverse()]);
    }
}
