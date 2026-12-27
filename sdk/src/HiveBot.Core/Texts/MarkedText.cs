namespace HiveBot.Texts;

public static class MarkedText
{
    public static string Fill(this string text, Mark mark, string value)
    {
        return text.Fill(mark.ToWord(), value);
    }
}
