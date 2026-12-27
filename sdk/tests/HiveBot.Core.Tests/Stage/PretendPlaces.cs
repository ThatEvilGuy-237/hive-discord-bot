using HiveBot.Channels;
using HiveBot.Speaking;
using HiveBot.Talking;

namespace HiveBot.Tests.Stage;

public sealed class PretendPlaces(PretendRoom room, ChannelStore channels) : IPlaces
{
    public ChannelSettings? SettingsOf(Place place)
    {
        return channels.Find(place);
    }

    public Task<IRoom?> RoomOfAsync(Place place, CancellationToken stop)
    {
        return Task.FromResult<IRoom?>(room);
    }
}
