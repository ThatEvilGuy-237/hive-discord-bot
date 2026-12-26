namespace HiveBot.Tools;

public sealed record ToolBox(Type Type, IReadOnlyList<string> OnlyFor)
{
    public bool IsFor(string agent)
    {
        return OnlyFor.Count == 0 || OnlyFor.Contains(agent);
    }
}
