using HiveBot.Channels;
using HiveBot.Context;
using HiveBot.DiscordNet.Connection;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Speaking;

namespace HiveBot.DiscordNet.Tests.Stage;

public sealed class DiscordPlaces(ChannelStore channels, DiscordRooms rooms, DiscordGateway gateway) : IPlaces
{
    public ChannelSettings? SettingsOf(Place place)
    {
        return channels.Find(place);
    }

    public Task<IRoom?> RoomOfAsync(Place place, CancellationToken stop)
    {
        return rooms.FindAsync(place, gateway.Client);
    }
}
