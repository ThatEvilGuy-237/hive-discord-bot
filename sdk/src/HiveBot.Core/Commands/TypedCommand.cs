using System.Text.RegularExpressions;

namespace HiveBot.Commands;

public sealed partial record TypedCommand(string Name, IReadOnlyDictionary<string, object> Given)
{
    public static TypedCommand? Read(string text, IReadOnlyList<OwnCommand> known)
    {
        Match typed = Shape().Match(text.Trim());
        if (!typed.Success)
        {
            return null;
        }

        string name = typed.Groups["name"].Value;
        string rest = typed.Groups["rest"].Value.Trim();
        IReadOnlyList<OwnOption> options = known.FirstOrDefault((OwnCommand one) => one.Name == name)?.Options ?? [];
        return new TypedCommand(name, ReadOptions(rest, options));
    }

    private static Dictionary<string, object> ReadOptions(string rest, IReadOnlyList<OwnOption> options)
    {
        Dictionary<string, object> given = [];
        if (rest.Length == 0 || options.Count == 0)
        {
            return given;
        }

        List<(int At, int Begin, string Name)> marks = [];
        foreach (OwnOption option in options)
        {
            Match mark = Regex.Match(rest, $@"(?<=^|\s){Regex.Escape(option.Name)}:", RegexOptions.CultureInvariant);
            if (mark.Success)
            {
                marks.Add((mark.Index, mark.Index + mark.Length, option.Name));
            }
        }

        if (marks.Count == 0)
        {
            given[options[0].Name] = rest;
            return given;
        }

        marks.Sort();
        for (int number = 0; number < marks.Count; number += 1)
        {
            int end = number + 1 < marks.Count ? marks[number + 1].At : rest.Length;
            given[marks[number].Name] = rest[marks[number].Begin..end].Trim();
        }

        return given;
    }

    [GeneratedRegex(@"^/(?<name>[a-z0-9-]{1,32})(?<rest>\s.*)?$", RegexOptions.CultureInvariant | RegexOptions.Singleline)]
    private static partial Regex Shape();
}
