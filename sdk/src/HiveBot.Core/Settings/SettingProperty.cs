using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace HiveBot.Settings;

public sealed class SettingProperty
{
    public SettingProperty(PropertyInfo property, SettingAttribute attribute)
    {
        Property = property;
        Attribute = attribute;
        Type? inside = Nullable.GetUnderlyingType(property.PropertyType);
        Type = inside ?? property.PropertyType;
        MayBeEmpty = inside is not null;
    }

    public PropertyInfo Property { get; }

    public SettingAttribute Attribute { get; }

    public Type Type { get; }

    public bool MayBeEmpty { get; }

    public string FullName => $"{Property.DeclaringType?.Name}.{Property.Name}";

    public bool CanChange => Property.GetGetMethod() is not null && Property.GetSetMethod() is not null;

    public RangeAttribute? Range => Property.GetCustomAttribute<RangeAttribute>();

    public int? LongestText => Property.GetCustomAttribute<MaxLengthAttribute>()?.Length;

    public bool IsRequired => Property.IsDefined(typeof(RequiredAttribute));

    public bool IsOne<TValue>()
    {
        return Type == typeof(TValue);
    }

    public bool IsMany<TValue>()
    {
        return Type != typeof(string) && typeof(IEnumerable<TValue>).IsAssignableFrom(Type);
    }
}
