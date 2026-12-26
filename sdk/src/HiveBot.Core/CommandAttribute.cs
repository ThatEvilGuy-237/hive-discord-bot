namespace HiveBot;

[AttributeUsage(AttributeTargets.Method)]
public sealed class CommandAttribute(string name, string about) : Attribute
{
    public string Name { get; } = name;

    public string About { get; } = about;

    public bool OnlyForYou { get; set; }

    public WhoMayUse Who { get; set; }
}
