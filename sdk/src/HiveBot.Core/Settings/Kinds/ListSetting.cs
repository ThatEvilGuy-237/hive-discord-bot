using System.Text.Json;

namespace HiveBot.Settings.Kinds;

public sealed class ListSetting(SettingProperty property) : SettingField(property)
{
    private const int MostLines = 100;
    private const int LongestLine = 300;

    public override SettingKind Kind => SettingKind.List;

    public override bool IsMany => true;

    public override bool MayBeEmpty => true;

    public override int? Longest => LongestLine;

    public override JsonElement Check(JsonElement given, JsonElement now, IPickFinder picks)
    {
        IReadOnlyList<string> lines = ReadLines(given);
        bool hasLongLines = lines.Any((string line) => line.Length > LongestLine);
        if (hasLongLines || lines.Count > MostLines)
        {
            throw Refuse($"write at most {MostLines} lines of {LongestLine} characters.");
        }

        return JsonSerializer.SerializeToElement(lines);
    }

    private IReadOnlyList<string> ReadLines(JsonElement given)
    {
        if (given.ValueKind != JsonValueKind.Array)
        {
            throw Refuse("write a list of texts.");
        }

        List<string> lines = [];
        foreach (JsonElement value in given.EnumerateArray())
        {
            string line = value.ValueKind == JsonValueKind.String ? value.GetString()!.Trim() : throw Refuse("write a list of texts.");
            if (line.Length > 0)
            {
                lines.Add(line);
            }
        }

        return lines;
    }
}
