using System.Reflection;
using HiveBot.Settings.Kinds;

namespace HiveBot.Settings;

internal static class SettingMaker
{
    public static bool HasSettings(Type type)
    {
        return type.IsClass && ReadProperties(type).Count > 0;
    }

    public static IReadOnlyList<SettingField> MakeAll(object settings, ISecretProtector secrets)
    {
        IReadOnlyList<SettingProperty> properties = ReadProperties(settings.GetType());
        return [.. properties.Select((SettingProperty property) => Make(property, settings, secrets))];
    }

    private static IReadOnlyList<SettingProperty> ReadProperties(Type type)
    {
        List<SettingProperty> properties = [];
        foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            SettingAttribute? attribute = property.GetCustomAttribute<SettingAttribute>();
            if (attribute is not null)
            {
                properties.Add(new SettingProperty(property, attribute));
            }
        }

        return properties;
    }

    private static SettingField Make(SettingProperty property, object settings, ISecretProtector secrets)
    {
        if (!property.CanChange)
        {
            throw new InvalidOperationException($"{property.FullName} needs \"get; set;\" to be a setting.");
        }

        if (property.IsOne<string>())
        {
            string? usual = (string?)property.Property.GetValue(settings);
            return property.Attribute.Secret ? new SecretSetting(property, secrets) : new TextSetting(property, usual);
        }

        if (property.IsOne<bool>() && !property.MayBeEmpty)
        {
            return new SwitchSetting(property);
        }

        if (property.IsOne<TimeSpan>())
        {
            return new TimeSetting(property);
        }

        if (property.Type.IsEnum)
        {
            return new ChoiceSetting(property);
        }

        if (NumberSetting.Fits(property))
        {
            return new NumberSetting(property);
        }

        if (property.IsMany<string>())
        {
            return new ListSetting(property);
        }

        return MakePick(property) ?? throw new InvalidOperationException(SayWhatFits(property));
    }

    private static PickSetting? MakePick(SettingProperty property)
    {
        if (property.IsOne<Place>() || property.IsMany<Place>())
        {
            return new PickSetting(property, SettingKind.Channel, property.IsMany<Place>());
        }

        if (property.IsOne<Role>() || property.IsMany<Role>())
        {
            return new PickSetting(property, SettingKind.Role, property.IsMany<Role>());
        }

        if (property.IsOne<Agent>() || property.IsMany<Agent>())
        {
            return new PickSetting(property, SettingKind.Agent, property.IsMany<Agent>());
        }

        return null;
    }

    private static string SayWhatFits(SettingProperty property)
    {
        return $"{property.FullName} cannot be a setting. Use bool, a number, a text, an enum, TimeSpan, "
            + "a list of texts, or one or more of Place, Role and Agent.";
    }
}
