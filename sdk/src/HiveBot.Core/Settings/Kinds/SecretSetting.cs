using System.Reflection;
using System.Text.Json;

namespace HiveBot.Settings.Kinds;

public sealed class SecretSetting(PropertyInfo property, SettingAttribute mark, ISeal seal) : OwnSetting(property, mark)
{
    private const int LongestSecret = 1000;

    public override SettingKind Kind => SettingKind.Secret;

    public override bool MayBeEmpty => true;

    public override int? Longest => LongestSecret;

    public override JsonElement Check(JsonElement given, JsonElement now, IPicks picks)
    {
        string text = given.ValueKind == JsonValueKind.String ? given.GetString()!.Trim() : throw Refuse("write or paste it here.");
        return text.Length <= LongestSecret ? JsonSerializer.SerializeToElement(text) : throw Refuse($"write at most {LongestSecret} characters.");
    }

    public override JsonElement Show(JsonElement now)
    {
        return JsonSerializer.SerializeToElement(!string.IsNullOrEmpty(now.GetString()));
    }

    public override JsonElement Keep(JsonElement now)
    {
        return JsonSerializer.SerializeToElement(seal.Close(now.GetString() ?? string.Empty));
    }

    public override JsonElement Open(JsonElement kept)
    {
        return JsonSerializer.SerializeToElement(seal.Open(kept.GetString()) ?? string.Empty);
    }
}
