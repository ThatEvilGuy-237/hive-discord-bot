using HiveBot.Ids;

namespace HiveBot.DiscordNet.Servers;

public sealed record ServerCard(
    ServerId Id,
    string Name,
    string? PictureUrl,
    IReadOnlyList<ChannelCard> Channels,
    IReadOnlyList<RoleCard> Roles);
