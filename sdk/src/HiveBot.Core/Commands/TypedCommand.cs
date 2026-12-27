using System.Text.RegularExpressions;

namespace HiveBot.Commands;

public sealed partial record TypedCommand(string Name, IReadOnlyDictionary<string, object> Given)
{
    public static TypedCommand? Read(string text, IReadOnlyList<CommandInfo> known)
    {
        Match typed = Shape().Match(text.Trim());
        if (!typed.Success)
        {
            return null;
        }

        string name = typed.Groups["name"].Value;
        string rest = typed.Groups["rest"].Value.Trim();
        CommandInfo? command = known.FirstOrDefault((CommandInfo candidate) => candidate.Name == name);
        return new TypedCommand(name, ReadOptions(rest, command?.Options ?? []));
    }

    private static Dictionary<string, object> ReadOptions(string rest, IReadOnlyList<OptionInfo> options)
    {
        if (rest.Length == 0 || options.Count == 0)
        {
            return [];
        }

        IReadOnlyList<OptionMark> marks = FindMarks(rest, options);
        if (marks.Count > 0)
        {
            return ReadMarked(rest, marks);
        }

        Dictionary<string, object> given = [];
        given[options[0].Name] = rest;
        return given;
    }

    private static IReadOnlyList<OptionMark> FindMarks(string rest, IReadOnlyList<OptionInfo> options)
    {
        List<OptionMark> marks = [];
        foreach (OptionInfo option in options)
        {
            Match mark = Regex.Match(rest, $@"(?<=^|\s){Regex.Escape(option.Name)}:", RegexOptions.CultureInvariant);
            if (mark.Success)
            {
                marks.Add(new OptionMark(option.Name, mark.Index, mark.Index + mark.Length));
            }
        }

        return marks;
    }

    private static Dictionary<string, object> ReadMarked(string rest, IReadOnlyList<OptionMark> marks)
    {
        Dictionary<string, object> given = [];
        int end = rest.Length;
        foreach (OptionMark mark in marks.OrderByDescending((OptionMark mark) => mark.At))
        {
            given[mark.Name] = rest[mark.Begin..end].Trim();
            end = mark.At;
        }

        return given;
    }

    [GeneratedRegex(@"^/(?<name>[a-z0-9-]{1,32})(?<rest>\s.*)?$", RegexOptions.CultureInvariant | RegexOptions.Singleline)]
    private static partial Regex Shape();
}
