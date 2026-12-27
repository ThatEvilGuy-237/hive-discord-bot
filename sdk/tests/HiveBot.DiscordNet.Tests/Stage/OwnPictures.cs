using HiveBot.DiscordNet.Rooms;

namespace HiveBot.DiscordNet.Tests.Stage;

public sealed class OwnPictures(PictureStore pictures) : IAgentPictures
{
    public string? MarkOf(string agent)
    {
        return pictures.ChangedAt(agent)?.ToString();
    }

    public Task<byte[]?> ReadAsync(string agent, CancellationToken stop)
    {
        return pictures.ReadAsync(agent, stop);
    }
}
