using System.Text.Json;

namespace HiveBot.Settings.Kinds;

public sealed class SwitchSetting(SettingProperty property) : SettingField(property)
{
    public override SettingKind Kind => SettingKind.Switch;

    public override JsonElement Check(JsonElement given, JsonElement now, IPickFinder picks)
    {
        return given.ValueKind is JsonValueKind.True or JsonValueKind.False ? given : throw Refuse("switch it on or off.");
    }
}
