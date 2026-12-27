using Hive.Contracts.Agents;
using HiveBot.Ids;
using HiveBot.Texts;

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

    public AgentView? Find(AgentId id)
    {
        return All.FirstOrDefault((AgentView agent) => agent.Name == id.Text);
    }

    public string NameOf(AgentId id)
    {
        return Find(id)?.DisplayName ?? id.Text;
    }

    public bool KnowsPeople(AgentId id)
    {
        AgentView? agent = Find(id);
        if (agent is null)
        {
            return false;
        }

        return agent.KnowsPeople || agent.Remembers == WayToRemember.Personal.ToWord() || agent.Remembers == WayToRemember.Story.ToWord();
    }

    public string? PageOf(AgentId id, Guid run)
    {
        string? page = Find(id)?.Page;
        return page is null ? null : new Uri(new Uri(page), $"../runs/{run}").AbsoluteUri;
    }
}
