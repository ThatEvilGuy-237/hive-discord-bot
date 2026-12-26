namespace HiveBot.DiscordNet.Rooms;

public interface IAgentPictures
{
    string? MarkOf(string agent);

    Task<byte[]?> ReadAsync(string agent, CancellationToken stop);
}
