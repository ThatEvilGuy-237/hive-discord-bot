namespace HiveBot.Hive;

internal static class ApprovalNote
{
    private const string Begins = "\n\nA person approved this:";

    public static string RemoveFrom(string text)
    {
        int at = text.LastIndexOf(Begins, StringComparison.Ordinal);
        return at < 0 ? text : text[..at];
    }
}
