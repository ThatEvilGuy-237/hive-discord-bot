namespace HiveBot;

[AttributeUsage(AttributeTargets.Method)]
public sealed class ToolAttribute : Attribute
{
    public bool ReadsOnly { get; set; }
}
