namespace HiveBot.DiscordNet.Servers;

public sealed record ServerCard(
    string Id,
    string Name,
    string? PictureUrl,
    IReadOnlyList<ChannelCard> Channels,
    IReadOnlyList<RoleCard> Roles);
