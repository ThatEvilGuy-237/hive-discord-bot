namespace HiveBot.DiscordNet.Servers;

public sealed record ChannelCard(string Id, string Name, string? Group, bool MayRead, bool MayWrite, bool IsOpen);
