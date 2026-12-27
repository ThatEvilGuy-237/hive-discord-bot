using HiveBot.Settings;

namespace HiveBot.Tests.Stage;

public sealed class PretendProtector : ISecretProtector
{
    public string Protect(string secret)
    {
        return Turn(secret);
    }

    public string? Unprotect(string? closed)
    {
        return closed is null ? null : Turn(closed);
    }

    private static string Turn(string text)
    {
        return new string([.. text.Reverse()]);
    }
}
