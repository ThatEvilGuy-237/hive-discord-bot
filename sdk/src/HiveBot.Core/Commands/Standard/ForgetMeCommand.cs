using Hive.Contracts.Agents;
using HiveBot.Channels;
using HiveBot.Hive;
using HiveBot.Ids;
using HiveBot.Listening;

namespace HiveBot.Commands.Standard;

public sealed class ForgetMeCommand(
    Talk talk,
    ChannelStore channels,
    IHive hive,
    KnownAgents agents,
    OptedOutPeople optedOut,
    BotWords words)
{
    [Command("forget-me", "Forget everything about me, and stop listening to me", OnlyForYou = true)]
    public async Task<string> ForgetMe(CancellationToken stop)
    {
        await optedOut.AddAsync(talk.Person.Id, stop);
        foreach (AgentId agent in FindEveryAgent())
        {
            await hive.ForgetAsync(agent, talk.Person.Id, stop);
        }

        return words.Forgotten;
    }

    private IEnumerable<AgentId> FindEveryAgent()
    {
        IEnumerable<AgentId> known = agents.All.Select((AgentView agent) => new AgentId(agent.Name));
        IEnumerable<AgentId> inChannels = channels.All.Select((ChannelSettings channel) => channel.Agent);
        return inChannels.Union(known);
    }
}
