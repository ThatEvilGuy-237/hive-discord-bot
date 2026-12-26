namespace HiveBot.Channels;

public sealed class ChannelBook(BotShelf shelf)
{
    private readonly ShelfList<ChannelSettings> channels = new ShelfList<ChannelSettings>(shelf, "channels");

    public event Action? Changed;

    public IReadOnlyList<ChannelSettings> All => channels.All;

    public Task OpenAsync(CancellationToken stop)
    {
        return channels.OpenAsync(stop);
    }

    public ChannelSettings? Find(Place place)
    {
        return place.IsPrivate ? Find(ChannelSettings.PrivateTalks) : Find(place.Id) ?? (place.Parent is null ? null : Find(place.Parent));
    }

    public ChannelSettings? Find(string id)
    {
        return All.FirstOrDefault((ChannelSettings one) => one.Id == id);
    }

    public async Task SaveAsync(ChannelSettings settings, CancellationToken stop)
    {
        await channels.PutAsync(settings, (ChannelSettings one) => one.Id == settings.Id, stop);
        Changed?.Invoke();
    }

    public async Task RemoveAsync(string id, CancellationToken stop)
    {
        await channels.RemoveAsync((ChannelSettings one) => one.Id == id, stop);
        Changed?.Invoke();
    }
}
