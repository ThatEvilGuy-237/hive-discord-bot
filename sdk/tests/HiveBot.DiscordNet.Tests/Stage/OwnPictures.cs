using HiveBot.DiscordNet.Rooms;
using HiveBot.Ids;
using HiveBot.Storage;

namespace HiveBot.DiscordNet.Tests.Stage;

public sealed class OwnPictures(PictureStore pictures) : IAgentPictures
{
    public string? VersionOf(AgentId agent)
    {
        return pictures.ChangedAt(agent.Text)?.ToString();
    }

    public Task<byte[]?> ReadAsync(AgentId agent, CancellationToken stop)
    {
        return pictures.ReadAsync(agent.Text, stop);
    }
}
