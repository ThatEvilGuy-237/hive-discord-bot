using Discord;
using Discord.WebSocket;
using HiveBot.DiscordNet.Connection;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Ids;

namespace HiveBot.DiscordNet.Servers;

public sealed class ServerMap(DiscordGateway gateway)
{
    public IReadOnlyList<ServerCard> Read()
    {
        IEnumerable<SocketGuild> servers = gateway.Client?.Guilds ?? [];
        return [.. servers.OrderBy((SocketGuild server) => server.Name).Select(Describe)];
    }

    public FoundChannel? FindChannel(PlaceId id)
    {
        foreach (ServerCard server in Read())
        {
            ChannelCard? found = server.Channels.FirstOrDefault((ChannelCard channel) => channel.Id == id);
            if (found is not null)
            {
                return new FoundChannel(server, found);
            }
        }

        return null;
    }

    public RoleCard? FindRole(RoleId id)
    {
        IEnumerable<RoleCard> roles = Read().SelectMany((ServerCard server) => server.Roles);
        return roles.FirstOrDefault((RoleCard role) => role.Id == id);
    }

    private static ServerCard Describe(SocketGuild server)
    {
        return new ServerCard(new ServerId(server.Id.ToString()), server.Name, server.IconUrl, ReadChannels(server), ReadRoles(server));
    }

    private static IReadOnlyList<ChannelCard> ReadChannels(SocketGuild server)
    {
        IEnumerable<SocketGuildChannel> channels = server.Channels.Where(IsForTexts);
        return [.. channels.OrderBy(HeightOfGroup).ThenBy((SocketGuildChannel channel) => channel.Position).Select(Describe)];
    }

    private static IReadOnlyList<RoleCard> ReadRoles(SocketGuild server)
    {
        IEnumerable<SocketRole> roles = server.Roles.Where((SocketRole role) => !role.IsEveryone && !role.IsManaged);
        return [.. roles.OrderByDescending((SocketRole role) => role.Position).Select(Describe)];
    }

    private static RoleCard Describe(SocketRole role)
    {
        return new RoleCard(new RoleId(role.Id.ToString()), role.Name);
    }

    private static ChannelCard Describe(SocketGuildChannel channel)
    {
        ChannelPermissions mine = channel.Guild.CurrentUser.GetPermissions(channel);
        bool mayRead = mine.ViewChannel;
        bool mayWrite = mayRead && (channel is SocketForumChannel ? mine.SendMessagesInThreads : mine.SendMessages);
        PlaceId id = new PlaceId(channel.Id.ToString());
        return new ChannelCard(id, channel.Name, GroupOf(channel)?.Name, mayRead, mayWrite, PlaceMaker.IsOpen(channel));
    }

    private static bool IsForTexts(SocketGuildChannel channel)
    {
        if (channel is SocketForumChannel)
        {
            return true;
        }

        return channel is SocketTextChannel and not SocketThreadChannel and not SocketVoiceChannel;
    }

    private static int HeightOfGroup(SocketGuildChannel channel)
    {
        ICategoryChannel? group = GroupOf(channel);
        return group is null ? 0 : group.Position + 1;
    }

    private static ICategoryChannel? GroupOf(SocketGuildChannel channel)
    {
        ulong? group = (channel as INestedChannel)?.CategoryId;
        return group is null ? null : channel.Guild.GetCategoryChannel(group.Value);
    }
}
