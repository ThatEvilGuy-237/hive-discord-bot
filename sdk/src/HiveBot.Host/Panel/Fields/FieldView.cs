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
        if (settings is null)
        {
            return [];
        }

        return [.. settings.All.Select((OwnSetting setting) => Of(setting, settings))];
    }

    private static FieldView Of(OwnSetting setting, OwnSettings settings)
    {
        FieldView view = new FieldView(setting.Name, setting.Title, setting.Kind, settings.ShowNow(setting), settings.ShowUsual(setting));
        return view with
        {
            Hint = setting.Hint,
            Group = setting.Group,
            IsMany = setting.IsMany,
            MayBeEmpty = setting.MayBeEmpty,
            Least = setting.Least,
            Most = setting.Most,
            Longest = setting.Longest,
            Lines = setting.Lines,
            Choices = setting.Choices,
            Marks = setting.Marks,
        };
    }
}
