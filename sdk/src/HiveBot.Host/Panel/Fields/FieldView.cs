using System.Text.Json;
using HiveBot.Settings;

namespace HiveBot.Host.Panel.Fields;

public sealed record FieldView(string Name, string Title, SettingKind Kind, JsonElement Value, JsonElement Usual)
{
    public string? Hint { get; init; }

    public string? Group { get; init; }

    public bool IsMany { get; init; }

    public bool MayBeEmpty { get; init; }

    public double? Least { get; init; }

    public double? Most { get; init; }

    public int? Longest { get; init; }

    public int Lines { get; init; }

    public IReadOnlyList<SettingChoice> Choices { get; init; } = [];

    public IReadOnlyList<string> Marks { get; init; } = [];

    public static IReadOnlyList<FieldView> AllOf(OwnSettings? settings)
    {
        return settings is null ? [] : [.. settings.All.Select((OwnSetting one) => Of(one, settings))];
    }

    private static FieldView Of(OwnSetting one, OwnSettings settings)
    {
        return new FieldView(one.Name, one.Title, one.Kind, settings.NowOf(one), settings.UsualOf(one)) with
        {
            Hint = one.Hint,
            Group = one.Group,
            IsMany = one.IsMany,
            MayBeEmpty = one.MayBeEmpty,
            Least = one.Least,
            Most = one.Most,
            Longest = one.Longest,
            Lines = one.Lines,
            Choices = one.Choices,
            Marks = one.Marks,
        };
    }
}
