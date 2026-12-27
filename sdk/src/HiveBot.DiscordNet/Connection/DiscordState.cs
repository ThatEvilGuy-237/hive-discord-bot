namespace HiveBot.DiscordNet.Connection;

public sealed record DiscordState(DiscordStatus Status, string? Problem = null);
