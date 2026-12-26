using Hive.Contracts.Agents;
using HiveBot.Channels;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Hive;

namespace HiveBot.Host.Panel.Agents;

public sealed class AgentCards(KnownAgents agents, ChannelBook channels, IAgentPictures pictures)
{
    public IReadOnlyList<AgentCard> Read()
    {
        return [.. agents.All.Select(Describe)];
    }

    public AgentCard Describe(AgentView agent)
    {
        IReadOnlyList<string> places = [.. channels.All.Where((ChannelSettings one) => one.Agent == agent.Name && one.IsOn).Select((ChannelSettings one) => one.Name)];
        return new AgentCard(agent.Name, agent.DisplayName, agent.Remembers, agent.KnowsPeople, agent.Careful, agent.Problem, agent.Page, pictures.MarkOf(agent.Name), places);
    }
}
