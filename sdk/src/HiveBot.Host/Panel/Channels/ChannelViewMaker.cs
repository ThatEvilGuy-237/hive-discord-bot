using HiveBot.Channels;
using HiveBot.DiscordNet.Connection;
using HiveBot.DiscordNet.Servers;
using HiveBot.Ids;

namespace HiveBot.Host.Panel.Channels;

public sealed class ChannelViewMaker(ChannelStore channels, ServerMap servers, DiscordGateway gateway)
{
    public IReadOnlyList<ChannelView> Read()
    {
        return [.. channels.All.Select(Describe)];
    }

    public ChannelView Describe(ChannelSettings settings)
    {
        bool isPrivate = settings.Id == PlaceId.PrivateTalks;
        FoundChannel? found = servers.FindChannel(settings.Id);
        bool isGone = !isPrivate && IsGone(found);
        string name = found?.Channel.Name ?? settings.Name;
        string? serverName = found?.Server.Name ?? settings.ServerName;
        return new ChannelView(settings.Id, name, serverName, settings.Agent, settings.Way, settings.Hears, settings.IsOn, isPrivate, isGone);
    }

    private bool IsGone(FoundChannel? found)
    {
        if (gateway.State.Status != DiscordStatus.On)
        {
            return false;
        }

        return found is null || !found.Channel.MayWrite;
    }
}
