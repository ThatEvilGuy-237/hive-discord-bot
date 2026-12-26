using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Connections;
using HiveBot.Host.Panel.Agents;

namespace HiveBot.Host.Panel.Around;

public sealed class AroundReader(HiveConnection hive, ServerMap servers, AgentCards agents)
{
    public async Task<AroundCards> ReadAsync(CancellationToken stop)
    {
        await hive.TryReadingAgentsAsync(stop);
        return new AroundCards(servers.Read(), agents.Read());
    }
}
