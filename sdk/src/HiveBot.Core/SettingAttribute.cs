namespace HiveBot;

[AttributeUsage(AttributeTargets.Property)]
public sealed class SettingAttribute(string title, string? hint = null) : Attribute
{
    public string Title { get; } = title;

    public string? Hint { get; } = hint;

    public string? Group { get; set; }

    public int Lines { get; set; } = 1;

    public bool Secret { get; set; }
}
