using System.ComponentModel;
using System.Reflection;
using System.Text.Json;

namespace HiveBot.Settings.Kinds;

public sealed class ChoiceSetting(PropertyInfo property, SettingAttribute mark, Type type, bool mayBeEmpty) : OwnSetting(property, mark)
{
    public override SettingKind Kind => SettingKind.Choice;

    public override bool MayBeEmpty => mayBeEmpty;

    public override IReadOnlyList<SettingChoice> Choices { get; } = [.. type.GetFields(BindingFlags.Public | BindingFlags.Static).Select(Describe)];

    public override JsonElement Check(JsonElement given, JsonElement now, IPicks picks)
    {
        bool isEmpty = given.ValueKind == JsonValueKind.Null && MayBeEmpty;
        bool isKnown = given.ValueKind == JsonValueKind.String && Choices.Any((SettingChoice one) => one.Value == given.GetString());
        return isEmpty || isKnown ? given : throw Refuse("choose one of the answers.");
    }

    private static SettingChoice Describe(FieldInfo one)
    {
        string value = JsonNamingPolicy.KebabCaseLower.ConvertName(one.Name);
        string words = value.Replace('-', ' ');
        return new SettingChoice(value, one.GetCustomAttribute<DescriptionAttribute>()?.Description ?? char.ToUpperInvariant(words[0]) + words[1..]);
    }
}
