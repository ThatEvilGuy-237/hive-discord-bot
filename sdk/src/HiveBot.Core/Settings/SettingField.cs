using System.Reflection;
using System.Text.Json;

namespace HiveBot.Settings;

public abstract class SettingField
{
    private readonly PropertyInfo property;

    protected SettingField(SettingProperty source)
    {
        property = source.Property;
        Name = JsonNamingPolicy.CamelCase.ConvertName(property.Name);
        Title = source.Attribute.Title;
        Hint = source.Attribute.Hint;
        Group = source.Attribute.Group;
    }

    public string Name { get; }

    public string Title { get; }

    public string? Hint { get; }

    public string? Group { get; }

    public abstract SettingKind Kind { get; }

    public virtual bool IsMany => false;

    public virtual bool MayBeEmpty => false;

    public virtual double? Least => null;

    public virtual double? Most => null;

    public virtual int? Longest => null;

    public virtual int Lines => 1;

    public virtual IReadOnlyList<SettingChoice> Choices => [];

    public virtual IReadOnlyList<string> Marks => [];

    public abstract JsonElement Check(JsonElement given, JsonElement now, IPickFinder picks);

    public virtual JsonElement Show(JsonElement now)
    {
        return now;
    }

    public virtual JsonElement ToSaved(JsonElement now)
    {
        return now;
    }

    public virtual JsonElement FromSaved(JsonElement saved)
    {
        return saved;
    }

    public JsonElement Read(object settings)
    {
        return JsonSerializer.SerializeToElement(property.GetValue(settings), property.PropertyType, BotStorage.Json);
    }

    public bool TryWriting(object settings, JsonElement value)
    {
        try
        {
            property.SetValue(settings, value.Deserialize(property.PropertyType, BotStorage.Json));
            return true;
        }
        catch (Exception misfit) when (misfit is JsonException or ArgumentException)
        {
            return false;
        }
    }

    protected SettingRefusedException Refuse(string why)
    {
        return new SettingRefusedException($"{Title}: {why}");
    }
}
