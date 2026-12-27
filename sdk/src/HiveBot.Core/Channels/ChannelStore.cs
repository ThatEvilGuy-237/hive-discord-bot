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

    public ChannelSettings? Find(string id)
    {
        return All.FirstOrDefault((ChannelSettings channel) => channel.Id == id);
    }

    public ChannelSettings? Find(Place place)
    {
        if (place.IsPrivate)
        {
            return Find(ChannelSettings.PrivateTalks);
        }

        return Find(place.Id) ?? FindParent(place);
    }

    public async Task SaveAsync(ChannelSettings settings, CancellationToken stop)
    {
        await channels.PutAsync(settings, (ChannelSettings channel) => channel.Id == settings.Id, stop);
        Changed?.Invoke();
    }

    public async Task RemoveAsync(string id, CancellationToken stop)
    {
        await channels.RemoveAsync((ChannelSettings channel) => channel.Id == id, stop);
        Changed?.Invoke();
    }

    private ChannelSettings? FindParent(Place thread)
    {
        return thread.Parent is null ? null : Find(thread.Parent);
    }
}
