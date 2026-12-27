namespace HiveBot.Speaking;

public static class SilentAnswer
{
    private const string Words = "nothing to add";
    private const int LongestSilence = 30;

    public static bool IsSilent(string text)
    {
        string plain = text.Trim();
        if (plain.Length == 0)
        {
            return true;
        }

        return plain.Length < LongestSilence && plain.Contains(Words, StringComparison.OrdinalIgnoreCase);
    }
}
