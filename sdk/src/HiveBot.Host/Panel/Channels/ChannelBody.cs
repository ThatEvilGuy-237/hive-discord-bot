using HiveBot.Channels;

namespace HiveBot.Host.Panel.Channels;

public sealed record ChannelBody(string? Agent, SpeakWay Way, bool ListensAlong, bool IsOn);
