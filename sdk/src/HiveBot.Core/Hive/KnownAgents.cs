using Hive.Contracts.Agents;

namespace HiveBot.Hive;

public sealed class KnownAgents
{
    public string Host { get; private set; } = string.Empty;

    public IReadOnlyList<AgentView> All { get; private set; } = [];

    public void Replace(IReadOnlyList<AgentView> agents, Uri hive)
    {
        All = agents;
        Host = hive.Host;
    }

    public AgentView? Find(string name)
    {
        return All.FirstOrDefault((AgentView agent) => agent.Name == name);
    }

    public string NameOf(string name)
    {
        return Find(name)?.DisplayName ?? name;
    }

    public bool KnowsPeople(string name)
    {
        AgentView? agent = Find(name);
        if (agent is null)
        {
            return false;
        }

        return agent.KnowsPeople || agent.Remembers == WayToRemember.Personal.ToWord() || agent.Remembers == WayToRemember.Story.ToWord();
    }

    public string? PageOf(string name, Guid run)
    {
        string? page = Find(name)?.Page;
        return page is null ? null : new Uri(new Uri(page), $"../runs/{run}").AbsoluteUri;
    }
}
