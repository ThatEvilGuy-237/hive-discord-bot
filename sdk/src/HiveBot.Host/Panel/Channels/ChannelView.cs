using HiveBot.Channels;

namespace HiveBot.Host.Panel.Channels;

public sealed record ChannelView(string Id, string Name, string? ServerName, string Agent, SpeakWay Way, bool ListensAlong, bool IsOn, bool IsPrivate)
{
    public static ChannelView Of(ChannelSettings settings)
    {
        return new ChannelView(settings.Id, settings.Name, settings.ServerName, settings.Agent, settings.Way, settings.Hears, settings.IsOn, settings.Id == ChannelSettings.PrivateTalks);
    }
}
