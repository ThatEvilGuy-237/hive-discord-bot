namespace HiveBot;

public static class ShortText
{
    private const string Ellipsis = "…";

    public static string Shorten(this string text, int longest)
    {
        if (text.Length <= longest)
        {
            return text;
        }

        int end = longest - Ellipsis.Length;
        bool isInsideASign = char.IsHighSurrogate(text[end - 1]);
        return text[..(isInsideASign ? end - 1 : end)] + Ellipsis;
    }
}
