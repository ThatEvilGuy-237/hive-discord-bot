using System.Text.Json;
using System.Text.RegularExpressions;

namespace HiveBot.Settings.Kinds;

public sealed partial class TextSetting : SettingField
{
    public TextSetting(SettingProperty property, string? usual) : base(property)
    {
        Lines = property.Attribute.Lines;
        Longest = property.LongestText ?? DiscordLimits.Message;
        MayBeEmpty = !property.IsRequired;
        Marks = FindMarks(usual ?? string.Empty);
    }

    public override SettingKind Kind => SettingKind.Text;

    public override bool MayBeEmpty { get; }

    public override int? Longest { get; }

    public override int Lines { get; }

    public override IReadOnlyList<string> Marks { get; }

    public override JsonElement Check(JsonElement given, JsonElement now, IPickFinder picks)
    {
        string text = ReadText(given);
        if (text.Length == 0 && !MayBeEmpty)
        {
            throw Refuse("this cannot be empty.");
        }

        if (text.Length > Longest)
        {
            throw Refuse($"write at most {Longest} characters.");
        }

        return JsonSerializer.SerializeToElement(text);
    }

    private static IReadOnlyList<string> FindMarks(string text)
    {
        IEnumerable<string> found = Mark().Matches(text).Select((Match match) => match.Value);
        return [.. found.Distinct()];
    }

    private string ReadText(JsonElement given)
    {
        return given.ValueKind switch
        {
            JsonValueKind.String => given.GetString()!.Trim(),
            JsonValueKind.Null => string.Empty,
            _ => throw Refuse("write a text."),
        };
    }

    [GeneratedRegex(@"\{[a-z][a-z-]*\}", RegexOptions.CultureInvariant)]
    private static partial Regex Mark();
}
