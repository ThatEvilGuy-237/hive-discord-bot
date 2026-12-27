namespace HiveBot.Texts;

public static class ReadableName
{
    public static string ToSentence(this string name)
    {
        string words = name.Replace('_', ' ').Replace('-', ' ').Trim();
        return words.Length == 0 ? name : char.ToUpperInvariant(words[0]) + words[1..];
    }
}
