using HiveBot.Channels;

namespace HiveBot.Host.Panel.Channels;

public sealed record ChannelView(
    string Id,
    string Name,
    string? ServerName,
    string Agent,
    SpeakWay Way,
    bool ListensAlong,
    bool IsOn,
    bool IsPrivate,
    bool IsGone);
