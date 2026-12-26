using System.Reflection;
using System.Text.Json;

namespace HiveBot.Settings.Kinds;

public sealed class ListSetting(PropertyInfo property, SettingAttribute mark) : OwnSetting(property, mark)
{
    private const int MostLines = 100;
    private const int LongestLine = 300;

    public override SettingKind Kind => SettingKind.List;

    public override bool IsMany => true;

    public override bool MayBeEmpty => true;

    public override int? Longest => LongestLine;

    public override JsonElement Check(JsonElement given, JsonElement now, IPicks picks)
    {
        if (given.ValueKind != JsonValueKind.Array || given.EnumerateArray().Any((JsonElement one) => one.ValueKind != JsonValueKind.String))
        {
            throw Refuse("write a list of texts.");
        }

        IReadOnlyList<string> lines = [.. given.EnumerateArray().Select((JsonElement one) => one.GetString()!.Trim()).Where((string one) => one.Length > 0)];
        if (lines.Count > MostLines || lines.Any((string one) => one.Length > LongestLine))
        {
            throw Refuse($"write at most {MostLines} lines of {LongestLine} characters.");
        }

        return JsonSerializer.SerializeToElement(lines);
    }
}
