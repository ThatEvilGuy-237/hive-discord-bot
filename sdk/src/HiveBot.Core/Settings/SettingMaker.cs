using System.Reflection;
using HiveBot.Settings.Kinds;

namespace HiveBot.Settings;

internal static class SettingMaker
{
    public static bool HasSettings(Type type)
    {
        return type.IsClass && type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Any((PropertyInfo one) => one.IsDefined(typeof(SettingAttribute)));
    }

    public static OwnSetting? Make(PropertyInfo property, object settings, ISeal seal)
    {
        if (property.GetCustomAttribute<SettingAttribute>() is not SettingAttribute mark)
        {
            return null;
        }

        string name = $"{property.DeclaringType!.Name}.{property.Name}";
        if (property.GetSetMethod() is null || property.GetGetMethod() is null)
        {
            throw new InvalidOperationException($"{name} needs \"get; set;\" to be a setting.");
        }

        Type type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
        bool mayBeEmpty = type != property.PropertyType;
        if (type == typeof(bool) && !mayBeEmpty)
        {
            return new SwitchSetting(property, mark);
        }

        if (type == typeof(int) || type == typeof(long) || type == typeof(double) || type == typeof(decimal))
        {
            return new NumberSetting(property, mark, type, mayBeEmpty);
        }

        if (type == typeof(string))
        {
            return mark.Secret ? new SecretSetting(property, mark, seal) : new TextSetting(property, mark, (string?)property.GetValue(settings));
        }

        if (type == typeof(TimeSpan))
        {
            return new TimeSetting(property, mark, mayBeEmpty);
        }

        if (type.IsEnum)
        {
            return new ChoiceSetting(property, mark, type, mayBeEmpty);
        }

        return typeof(IEnumerable<string>).IsAssignableFrom(type)
            ? new ListSetting(property, mark)
            : MakePick<Place>(property, mark, SettingKind.Channel) ?? MakePick<Role>(property, mark, SettingKind.Role) ?? MakePick<Agent>(property, mark, SettingKind.Agent)
            ?? throw new InvalidOperationException($"{name} cannot be a setting. Use bool, a number, a text, an enum, TimeSpan, a list of texts, or one or more of Place, Role and Agent.");
    }

    private static PickSetting? MakePick<TPick>(PropertyInfo property, SettingAttribute mark, SettingKind kind) where TPick : IPick
    {
        bool isMany = typeof(IEnumerable<TPick>).IsAssignableFrom(property.PropertyType);
        return isMany || property.PropertyType == typeof(TPick) ? new PickSetting(property, mark, kind, isMany) : null;
    }
}
