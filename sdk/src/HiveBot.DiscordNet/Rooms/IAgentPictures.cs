using HiveBot.Ids;

namespace HiveBot.DiscordNet.Rooms;

public interface IAgentPictures
{
    string? VersionOf(AgentId agent);

    Task<byte[]?> ReadAsync(AgentId agent, CancellationToken stop);
}
