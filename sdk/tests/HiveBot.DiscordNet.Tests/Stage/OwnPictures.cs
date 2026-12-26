using HiveBot.DiscordNet.Rooms;

namespace HiveBot.DiscordNet.Tests.Stage;

public sealed class OwnPictures(PictureBook book) : IAgentPictures
{
    public string? MarkOf(string agent)
    {
        return book.ChangedAt(agent)?.ToString();
    }

    public Task<byte[]?> ReadAsync(string agent, CancellationToken stop)
    {
        return book.ReadAsync(agent, stop);
    }
}
