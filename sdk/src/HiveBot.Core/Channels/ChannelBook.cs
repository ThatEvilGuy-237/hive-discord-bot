namespace HiveBot.Channels;

public sealed class ChannelBook(BotShelf shelf)
{
    private const string Name = "channels";

    private IReadOnlyList<ChannelSettings> all = [];

    public event Action? Changed;

    public IReadOnlyList<ChannelSettings> All => all;

    public async Task OpenAsync(CancellationToken stop)
    {
        all = await shelf.ReadAsync<List<ChannelSettings>>(Name, stop) ?? [];
    }

    public ChannelSettings? Find(Place place)
    {
        return place.IsPrivate ? Find(ChannelSettings.PrivateTalks) : Find(place.Id) ?? (place.Parent is null ? null : Find(place.Parent));
    }

    public ChannelSettings? Find(string id)
    {
        return all.FirstOrDefault((ChannelSettings one) => one.Id == id);
    }

    public Task SaveAsync(ChannelSettings settings, CancellationToken stop)
    {
        return ChangeAsync((List<ChannelSettings> known) =>
        {
            int at = known.FindIndex((ChannelSettings one) => one.Id == settings.Id);
            if (at < 0)
            {
                known.Add(settings);
            }
            else
            {
                known[at] = settings;
            }
        }, stop);
    }

    public Task RemoveAsync(string id, CancellationToken stop)
    {
        return ChangeAsync((List<ChannelSettings> known) => known.RemoveAll((ChannelSettings one) => one.Id == id), stop);
    }

    private async Task ChangeAsync(Action<List<ChannelSettings>> change, CancellationToken stop)
    {
        all = await shelf.ChangeAsync<List<ChannelSettings>>(Name, (List<ChannelSettings>? known) =>
        {
            List<ChannelSettings> next = [.. known ?? []];
            change(next);
            return next;
        }, stop);
        Changed?.Invoke();
    }
}
