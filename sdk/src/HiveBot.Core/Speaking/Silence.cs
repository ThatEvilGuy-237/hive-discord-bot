namespace HiveBot.Speaking;

public static class Silence
{
    public const string Words = "(nothing to add)";

    private const int RoomForDecoration = 12;

    public static bool Is(string text)
    {
        string plain = text.Trim();
        return plain.Length == 0 || (plain.Length < Words.Length + RoomForDecoration && plain.Contains("nothing to add", StringComparison.OrdinalIgnoreCase));
    }
}
