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

    public static IReadOnlyList<FieldView> AllOf(SettingsForm? form)
    {
        if (form is null)
        {
            return [];
        }

        return [.. form.All.Select((SettingField field) => Of(field, form))];
    }

    private static FieldView Of(SettingField field, SettingsForm form)
    {
        FieldView view = new FieldView(field.Name, field.Title, field.Kind, form.ShowNow(field), form.ShowUsual(field));
        return view with
        {
            Hint = field.Hint,
            Group = field.Group,
            IsMany = field.IsMany,
            MayBeEmpty = field.MayBeEmpty,
            Least = field.Least,
            Most = field.Most,
            Longest = field.Longest,
            Lines = field.Lines,
            Choices = field.Choices,
            Marks = field.Marks,
        };
    }
}
