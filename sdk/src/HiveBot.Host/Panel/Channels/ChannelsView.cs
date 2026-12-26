using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Panel.Agents;

namespace HiveBot.Host.Panel.Channels;

public sealed record ChannelsView(
    IReadOnlyList<ChannelView> Channels,
    IReadOnlyList<ServerCard> Servers,
    IReadOnlyList<AgentCard> Agents,
    string? InviteLink);
