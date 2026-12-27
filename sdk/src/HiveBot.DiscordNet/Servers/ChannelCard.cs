using HiveBot.Ids;

namespace HiveBot.DiscordNet.Servers;

public sealed record ChannelCard(PlaceId Id, string Name, string? Group, bool MayRead, bool MayWrite, bool IsOpen);
