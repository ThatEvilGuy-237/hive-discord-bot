namespace HiveBot;

public static class FilledText
{
    public static string Fill(this string text, string mark, string value)
    {
        return text.Replace("{" + mark + "}", value, StringComparison.Ordinal);
    }
}
