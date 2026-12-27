using Discord;
using Discord.WebSocket;
using HiveBot.Ids;

namespace HiveBot.DiscordNet.Rooms;

public static class PlaceMaker
{
    public static Place Of(IChannel channel, IUser with, DiscordSocketClient client)
    {
        return channel switch
        {
            SocketThreadChannel thread => OfThread(thread),
            SocketGuildChannel open => OfChannel(open),
            _ => OfPrivateTalk(channel, with, client),
        };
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

    private static Place OfPrivateTalk(IChannel channel, IUser with, DiscordSocketClient client)
    {
        IEnumerable<SocketGuild> shared = client.Guilds.Where((SocketGuild server) => server.GetUser(with.Id) is not null);
        Place place = new Place(new PlaceId(channel.Id.ToString()), with.GlobalName ?? with.Username, PlaceKind.Private);
        return place with { HeardBy = [.. shared.Select(EverybodyOn)] };
    }

    private static Place OfChannel(SocketGuildChannel channel)
    {
        Place place = new Place(new PlaceId(channel.Id.ToString()), channel.Name, PlaceKind.Channel);
        return place with { Server = new ServerId(channel.Guild.Id.ToString()), HeardBy = [WhoHears(channel)] };
    }

    private static Place OfThread(SocketThreadChannel thread)
    {
        SocketGuildChannel parent = thread.ParentChannel ?? thread;
        string audience = thread.IsPrivateThread ? OnlyWhoIsIn(thread) : WhoHears(parent);
        Place place = new Place(new PlaceId(thread.Id.ToString()), thread.Name, PlaceKind.Thread);
        return place with { Parent = new PlaceId(parent.Id.ToString()), Server = new ServerId(thread.Guild.Id.ToString()), HeardBy = [audience] };
    }

    private static string WhoHears(SocketGuildChannel channel)
    {
        return IsOpen(channel) ? EverybodyOn(channel.Guild) : OnlyWhoIsIn(channel);
    }

    private static string EverybodyOn(SocketGuild server)
    {
        return $"server-{server.Id}";
    }

    private static string OnlyWhoIsIn(SocketGuildChannel channel)
    {
        return $"channel-{channel.Id}";
    }
}
