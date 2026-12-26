using Discord;
using Discord.WebSocket;
using HiveBot.DiscordNet.Lines;
using HiveBot.DiscordNet.Rooms;

namespace HiveBot.DiscordNet.Servers;

public sealed class ServerMap(DiscordLine line)
{
    public IReadOnlyList<ServerCard> Read()
    {
        return [.. (line.Client?.Guilds ?? []).OrderBy((SocketGuild server) => server.Name).Select(Describe)];
    }

    private static ServerCard Describe(SocketGuild server)
    {
        IEnumerable<SocketGuildChannel> places = server.Channels.Where((SocketGuildChannel one) => one is SocketTextChannel and not SocketThreadChannel and not SocketVoiceChannel or SocketForumChannel);
        IEnumerable<ChannelCard> channels = places.OrderBy(HeightOf).ThenBy((SocketGuildChannel one) => one.Position).Select((SocketGuildChannel one) => Describe(one, server));
        IEnumerable<RoleCard> roles = server.Roles.Where((SocketRole role) => !role.IsEveryone && !role.IsManaged).OrderByDescending((SocketRole role) => role.Position).Select((SocketRole role) => new RoleCard(role.Id.ToString(), role.Name));
        return new ServerCard(server.Id.ToString(), server.Name, server.IconUrl, [.. channels], [.. roles]);
    }

    private static ChannelCard Describe(SocketGuildChannel channel, SocketGuild server)
    {
        ChannelPermissions mine = server.CurrentUser.GetPermissions(channel);
        bool mayWrite = channel is SocketForumChannel ? mine.SendMessagesInThreads : mine.SendMessages;
        return new ChannelCard(channel.Id.ToString(), channel.Name, GroupOf(channel)?.Name, mine.ViewChannel, mine.ViewChannel && mayWrite, PlaceMaker.IsOpen(channel));
    }

    private static int HeightOf(SocketGuildChannel channel)
    {
        return GroupOf(channel) is ICategoryChannel group ? group.Position + 1 : 0;
    }

    private static ICategoryChannel? GroupOf(SocketGuildChannel channel)
    {
        return (channel as INestedChannel)?.CategoryId is ulong id ? channel.Guild.GetCategoryChannel(id) : null;
    }
}
