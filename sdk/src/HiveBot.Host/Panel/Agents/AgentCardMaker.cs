using Hive.Contracts.Agents;
using HiveBot.Channels;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Hive;
using HiveBot.Ids;
using HiveBot.Tools;

namespace HiveBot.Host.Panel.Agents;

public sealed class AgentCardMaker(KnownAgents agents, ChannelStore channels, ToolRegistry tools, IAgentPictures pictures)
{
    public IReadOnlyList<AgentCard> Read()
    {
        return [.. agents.All.Select(Describe)];
    }

    public AgentCard Describe(AgentView agent)
    {
        string? picture = pictures.VersionOf(new AgentId(agent.Name));
        return new AgentCard(
            agent.Name,
            agent.DisplayName,
            agent.Remembers,
            agent.KnowsPeople,
            agent.Careful && tools.AsksFirst,
            agent.Problem,
            agent.Page,
            picture,
            ReadChannels(agent));
    }

    private static AgentChannel Describe(ChannelSettings channel)
    {
        return new AgentChannel(channel.Name, channel.Id == PlaceId.PrivateTalks);
    }

    private IReadOnlyList<AgentChannel> ReadChannels(AgentView agent)
    {
        IEnumerable<ChannelSettings> mine = channels.All.Where((ChannelSettings channel) => channel.IsOn && channel.Agent.Text == agent.Name);
        return [.. mine.Select(Describe)];
    }
}
