namespace HiveBot.Texts;

internal static class SameName
{
    public static string? FindIn(IEnumerable<string> names)
    {
        HashSet<string> seen = [];
        return names.FirstOrDefault((string name) => !seen.Add(name));
    }
}
