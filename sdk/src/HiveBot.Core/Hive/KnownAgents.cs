using Hive.Contracts.Agents;

namespace HiveBot.Hive;

public sealed class KnownAgents
{
    public string Host { get; private set; } = string.Empty;

    public IReadOnlyList<AgentView> All { get; private set; } = [];

    public void Are(IReadOnlyList<AgentView> now, Uri at)
    {
        All = now;
        Host = at.Host;
    }

    public string NameOf(string agent)
    {
        return Find(agent)?.DisplayName ?? agent;
    }

    public bool KnowsPeople(string agent)
    {
        return Find(agent) is { KnowsPeople: true } or { Remembers: "personal" or "story" };
    }

    public string? PageOf(string agent, Guid run)
    {
        string? page = Find(agent)?.Page;
        int end = page?.LastIndexOf("/agents/", StringComparison.Ordinal) ?? -1;
        return end < 0 ? null : $"{page![..end]}/runs/{run}";
    }

    private AgentView? Find(string agent)
    {
        return All.FirstOrDefault((AgentView one) => one.Name == agent);
    }
}
