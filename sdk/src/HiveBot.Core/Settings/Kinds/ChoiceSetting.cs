using System.ComponentModel;
using System.Reflection;
using System.Text.Json;
using HiveBot.Texts;

namespace HiveBot.Settings.Kinds;

public sealed class ChoiceSetting(SettingProperty property) : SettingField(property)
{
    public override SettingKind Kind => SettingKind.Choice;

    public override bool MayBeEmpty { get; } = property.MayBeEmpty;

    public override IReadOnlyList<SettingChoice> Choices { get; } = ReadChoices(property.Type);

    public override JsonElement Check(JsonElement given, JsonElement now, IPickFinder picks)
    {
        if (given.ValueKind == JsonValueKind.Null && MayBeEmpty)
        {
            return given;
        }

        bool isText = given.ValueKind == JsonValueKind.String;
        bool isKnown = isText && Choices.Any((SettingChoice choice) => choice.Value == given.GetString());
        return isKnown ? given : throw Refuse("choose one of the answers.");
    }

    private static IReadOnlyList<SettingChoice> ReadChoices(Type type)
    {
        FieldInfo[] values = type.GetFields(BindingFlags.Public | BindingFlags.Static);
        return [.. values.Select(Describe)];
    }

    private static SettingChoice Describe(FieldInfo value)
    {
        string word = JsonNamingPolicy.KebabCaseLower.ConvertName(value.Name);
        string? title = value.GetCustomAttribute<DescriptionAttribute>()?.Description;
        return new SettingChoice(word, title ?? word.ToSentence());
    }
}
