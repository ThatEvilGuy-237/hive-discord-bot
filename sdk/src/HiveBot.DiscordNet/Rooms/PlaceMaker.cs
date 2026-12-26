using Discord;
using Discord.WebSocket;

namespace HiveBot.DiscordNet.Rooms;

public static class PlaceMaker
{
    public static Place Of(IChannel channel, IUser with, DiscordSocketClient client)
    {
        string id = channel.Id.ToString();
        if (channel is not SocketGuildChannel onAServer)
        {
            Place alone = new Place(id, with.GlobalName ?? with.Username, PlaceKind.Private);
            return alone with { HeardBy = [.. client.Guilds.Where((SocketGuild server) => server.GetUser(with.Id) is not null).Select(Everybody)] };
        }

        SocketThreadChannel? thread = onAServer as SocketThreadChannel;
        SocketGuildChannel home = thread?.ParentChannel ?? onAServer;
        string audience = thread is { IsPrivateThread: true } ? $"channel-{id}" : IsOpen(home) ? Everybody(home.Guild) : $"channel-{home.Id}";
        Place place = new Place(id, onAServer.Name, thread is null ? PlaceKind.Channel : PlaceKind.Thread);
        return place with { Parent = thread is null ? null : home.Id.ToString(), Server = home.Guild.Id.ToString(), HeardBy = [audience] };
    }

    public static bool IsOpen(SocketGuildChannel channel)
    {
        SocketRole everybody = channel.Guild.EveryoneRole;
        return channel.GetPermissionOverwrite(everybody)?.ViewChannel switch
        {
            PermValue.Allow => true,
            PermValue.Deny => false,
            _ => everybody.Permissions.ViewChannel,
        };
    }

    private static string Everybody(SocketGuild server)
    {
        return $"server-{server.Id}";
    }
}
