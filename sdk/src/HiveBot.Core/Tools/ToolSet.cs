using HiveBot.Ids;

namespace HiveBot.Tools;

public sealed record ToolSet(Type Type, IReadOnlyList<AgentId> OnlyFor)
{
    public bool IsFor(AgentId agent)
    {
        return OnlyFor.Count == 0 || OnlyFor.Contains(agent);
    }
}
