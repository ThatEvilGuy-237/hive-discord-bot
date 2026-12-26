using System.Reflection;
using System.Text.Json;

namespace HiveBot.Settings.Kinds;

public sealed class SwitchSetting(PropertyInfo property, SettingAttribute mark) : OwnSetting(property, mark)
{
    public override SettingKind Kind => SettingKind.Switch;

    public override JsonElement Check(JsonElement given, JsonElement now, IPicks picks)
    {
        return given.ValueKind is JsonValueKind.True or JsonValueKind.False ? given : throw Refuse("switch it on or off.");
    }
}
