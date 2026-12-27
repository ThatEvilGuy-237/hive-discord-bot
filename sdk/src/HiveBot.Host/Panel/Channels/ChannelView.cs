using HiveBot.Channels;
using HiveBot.Ids;

namespace HiveBot.Host.Panel.Channels;

public sealed record ChannelView(
    PlaceId Id,
    string Name,
    string? ServerName,
    AgentId Agent,
    SpeakWay Way,
    bool ListensAlong,
    bool IsOn,
    bool IsPrivate,
    bool IsGone);
