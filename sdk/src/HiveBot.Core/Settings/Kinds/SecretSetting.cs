using System.Text.Json;

namespace HiveBot.Settings.Kinds;

public sealed class SecretSetting(SettingProperty property, ISecretProtector secrets) : SettingField(property)
{
    private const int LongestSecret = 1000;

    public override SettingKind Kind => SettingKind.Secret;

    public override bool MayBeEmpty => true;

    public override int? Longest => LongestSecret;

    public override JsonElement Check(JsonElement given, JsonElement now, IPickFinder picks)
    {
        if (given.ValueKind != JsonValueKind.String)
        {
            throw Refuse("write or paste it here.");
        }

        string text = given.GetString()!.Trim();
        if (text.Length > LongestSecret)
        {
            throw Refuse($"write at most {LongestSecret} characters.");
        }

        return JsonSerializer.SerializeToElement(text);
    }

    public override JsonElement Show(JsonElement now)
    {
        bool isFilled = !string.IsNullOrEmpty(now.GetString());
        return JsonSerializer.SerializeToElement(isFilled);
    }

    public override JsonElement ToSaved(JsonElement now)
    {
        string secret = now.GetString() ?? string.Empty;
        return JsonSerializer.SerializeToElement(secrets.Protect(secret));
    }

    public override JsonElement FromSaved(JsonElement saved)
    {
        string? secret = secrets.Unprotect(saved.GetString());
        return JsonSerializer.SerializeToElement(secret ?? string.Empty);
    }
}
