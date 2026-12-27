namespace HiveBot.Speaking;

public static class SilentAnswer
{
    public const string Words = "nothing to add";
    private const int LongestSilentAnswer = 30;

    public static bool IsSilent(string text)
    {
        string plain = text.Trim();
        if (plain.Length == 0)
        {
            return true;
        }

        return plain.Length < LongestSilentAnswer && plain.Contains(Words, StringComparison.OrdinalIgnoreCase);
    }
}
