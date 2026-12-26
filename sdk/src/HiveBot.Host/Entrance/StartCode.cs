using System.Security.Cryptography;
using System.Text;

namespace HiveBot.Host.Entrance;

public sealed class StartCode
{
    private const int Bytes = 16;

    public string Text { get; } = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(Bytes));

    public bool Is(string? given)
    {
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(given ?? string.Empty), Encoding.UTF8.GetBytes(Text));
    }
}
