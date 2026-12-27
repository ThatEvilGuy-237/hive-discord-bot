using Hive.Contracts.Agents;
using HiveBot.Channels;
using HiveBot.Hive;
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
        foreach (string agent in FindEveryAgent())
        {
            await hive.ForgetAsync(agent, talk.Person.Id, stop);
        }

        return words.Forgotten;
    }

    private IEnumerable<string> FindEveryAgent()
    {
        IEnumerable<string> known = agents.All.Select((AgentView agent) => agent.Name);
        IEnumerable<string> inChannels = channels.All.Select((ChannelSettings channel) => channel.Agent);
        return inChannels.Union(known);
    }
}
