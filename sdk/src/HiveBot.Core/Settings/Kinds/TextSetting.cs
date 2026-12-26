using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace HiveBot.Settings.Kinds;

public sealed partial class TextSetting : OwnSetting
{
    private const int LongestOfDiscord = 2000;

    public TextSetting(PropertyInfo property, SettingAttribute mark, string? usual) : base(property, mark)
    {
        Lines = mark.Lines;
        Longest = property.GetCustomAttribute<MaxLengthAttribute>()?.Length ?? LongestOfDiscord;
        MayBeEmpty = property.GetCustomAttribute<RequiredAttribute>() is null;
        Marks = [.. Mark().Matches(usual ?? string.Empty).Select((Match one) => one.Value).Distinct()];
    }

    public override SettingKind Kind => SettingKind.Text;

    public override bool MayBeEmpty { get; }

    public override int? Longest { get; }

    public override int Lines { get; }

    public override IReadOnlyList<string> Marks { get; }

    public override JsonElement Check(JsonElement given, JsonElement now, IPicks picks)
    {
        string text = given.ValueKind switch
        {
            JsonValueKind.String => given.GetString()!.Trim(),
            JsonValueKind.Null => string.Empty,
            _ => throw Refuse("write a text."),
        };
        if (text.Length == 0 && !MayBeEmpty)
        {
            throw Refuse("this cannot be empty.");
        }

        return text.Length <= Longest ? JsonSerializer.SerializeToElement(text) : throw Refuse($"write at most {Longest} characters.");
    }

    [GeneratedRegex(@"\{[a-z][a-z-]*\}", RegexOptions.CultureInvariant)]
    private static partial Regex Mark();
}
