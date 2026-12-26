using System.Text.Json;

namespace HiveBot.Settings.Kinds;

public sealed class SwitchSetting(SettingProperty property) : OwnSetting(property)
{
    public override SettingKind Kind => SettingKind.Switch;

    public override JsonElement Check(JsonElement given, JsonElement now, IPicks picks)
    {
        return given.ValueKind is JsonValueKind.True or JsonValueKind.False ? given : throw Refuse("switch it on or off.");
    }
}
