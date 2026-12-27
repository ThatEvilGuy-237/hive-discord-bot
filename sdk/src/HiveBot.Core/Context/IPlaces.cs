using HiveBot.Channels;
using HiveBot.Speaking;

namespace HiveBot.Context;

public interface IPlaces
{
    ChannelSettings? SettingsOf(Place place);

    Task<IRoom?> RoomOfAsync(Place place, CancellationToken stop);
}
