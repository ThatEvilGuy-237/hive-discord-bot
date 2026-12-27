using HiveBot.Channels;
using HiveBot.Context;
using HiveBot.DiscordNet.Lines;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Speaking;

namespace HiveBot.Host.Practice;

public sealed class AllPlaces(ChannelStore channels, DiscordRooms rooms, DiscordLine line, PracticeRoom practice) : IPlaces
{
    public ChannelSettings? SettingsOf(Place place)
    {
        return place.Kind == PlaceKind.Practice ? practice.Settings : channels.Find(place);
    }

    public Task<IRoom?> RoomOfAsync(Place place, CancellationToken stop)
    {
        return place.Kind == PlaceKind.Practice ? Task.FromResult<IRoom?>(practice) : rooms.FindAsync(place, line.Client);
    }
}
