using HiveBot.Ids;
using HiveBot.Storage;

namespace HiveBot.Channels;

public sealed class ChannelStore(EngineStorage storage) : IStore, IChanges
{
    private readonly StoredList<ChannelSettings> channels = new StoredList<ChannelSettings>(storage, "channels");

    public event Action? Changed;

    public IReadOnlyList<ChannelSettings> All => channels.All;

    public Task LoadAsync(CancellationToken stop)
    {
        return channels.LoadAsync(stop);
    }

    public ChannelSettings? Find(PlaceId id)
    {
        return All.FirstOrDefault((ChannelSettings channel) => channel.Id == id);
    }

    public ChannelSettings? Find(Place place)
    {
        if (place.IsPrivate)
        {
            return Find(PlaceId.PrivateTalks);
        }

        return Find(place.Id) ?? FindParent(place);
    }

    public async Task SaveAsync(ChannelSettings settings, CancellationToken stop)
    {
        await channels.PutAsync(settings, (ChannelSettings channel) => channel.Id == settings.Id, stop);
        Changed?.Invoke();
    }

    public async Task RemoveAsync(PlaceId id, CancellationToken stop)
    {
        await channels.RemoveAsync((ChannelSettings channel) => channel.Id == id, stop);
        Changed?.Invoke();
    }

    private ChannelSettings? FindParent(Place thread)
    {
        return thread.Parent is null ? null : Find(thread.Parent);
    }
}
