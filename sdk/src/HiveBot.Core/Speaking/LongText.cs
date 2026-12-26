namespace HiveBot.Speaking;

public static class LongText
{
    private const string Fence = "```";
    private const int RoomForFences = 40;

    private static readonly string[] Seams = ["\n\n", "\n", ". ", "! ", "? ", " "];

    public static IReadOnlyList<string> Split(string text, int longest)
    {
        List<string> parts = [];
        string rest = text.Trim();
        while (rest.Length > longest)
        {
            int at = CutAt(rest, longest - RoomForFences);
            string part = rest[..at].TrimEnd();
            rest = rest[at..].TrimStart('\n', ' ');
            if (OpenFence(part) is string fence)
            {
                part += "\n" + Fence;
                rest = fence + "\n" + rest;
            }

            parts.Add(part);
        }

        if (rest.Length > 0)
        {
            parts.Add(rest);
        }

        return parts;
    }

    private static int CutAt(string text, int room)
    {
        foreach (string seam in Seams)
        {
            int at = text.LastIndexOf(seam, room - seam.Length, StringComparison.Ordinal);
            if (at >= room / 2)
            {
                return at + seam.TrimEnd().Length;
            }
        }

        return char.IsHighSurrogate(text[room - 1]) ? room - 1 : room;
    }

    private static string? OpenFence(string part)
    {
        string? open = null;
        foreach (string line in part.Split('\n'))
        {
            string start = line.TrimStart();
            if (start.StartsWith(Fence, StringComparison.Ordinal) && !start[Fence.Length..].Contains(Fence, StringComparison.Ordinal))
            {
                open = open is null ? FirstWordOf(start) : null;
            }
        }

        return open;
    }

    private static string FirstWordOf(string fence)
    {
        string word = fence.Split(' ')[0];
        return word.Length > RoomForFences / 2 ? Fence : word;
    }
}
