using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Connections;
using HiveBot.Host.Panel.Agents;

namespace HiveBot.Host.Panel.Choices;

public sealed class AvailableChoicesReader(HiveConnection hive, ServerMap servers, AgentCardMaker agents)
{
    public async Task<AvailableChoices> ReadAsync(CancellationToken stop)
    {
        await hive.TryReadingAgentsAsync(stop);
        return new AvailableChoices(servers.Read(), agents.Read());
    }
}
