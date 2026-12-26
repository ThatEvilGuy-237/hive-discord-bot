using HiveBot.Channels;
using HiveBot.DiscordNet.Lines;
using HiveBot.DiscordNet.Servers;

namespace HiveBot.Host.Panel.Channels;

public sealed class ChannelViews(ChannelBook channels, ServerMap servers, DiscordLine discord)
{
    public IReadOnlyList<ChannelView> Read()
    {
        return [.. channels.All.Select(Describe)];
    }

    public ChannelView Describe(ChannelSettings settings)
    {
        bool isPrivate = settings.Id == ChannelSettings.PrivateTalks;
        ServerCard? server = servers.Read().FirstOrDefault((ServerCard one) => one.Channels.Any((ChannelCard channel) => channel.Id == settings.Id));
        ChannelCard? channel = server?.Channels.First((ChannelCard one) => one.Id == settings.Id);
        bool isGone = !isPrivate && discord.State.Status == DiscordStatus.On && channel is not { MayWrite: true };
        return new ChannelView(
            settings.Id, channel?.Name ?? settings.Name, server?.Name ?? settings.ServerName, settings.Agent, settings.Way, settings.Hears, settings.IsOn, isPrivate, isGone);
    }
}
