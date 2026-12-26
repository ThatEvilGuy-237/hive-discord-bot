namespace HiveBot;

public sealed class ShelfList<TItem>(BotShelf shelf, string name)
{
    public IReadOnlyList<TItem> All { get; private set; } = [];

    public async Task OpenAsync(CancellationToken stop)
    {
        All = await shelf.ListAsync<TItem>(name, stop);
    }

    public Task AddAsync(TItem item, CancellationToken stop)
    {
        return ChangeAsync((List<TItem> items) => items.Add(item), stop);
    }

    public Task RemoveAsync(Predicate<TItem> isThatOne, CancellationToken stop)
    {
        return ChangeAsync((List<TItem> items) => items.RemoveAll(isThatOne), stop);
    }

    public Task PutAsync(TItem item, Predicate<TItem> isThatOne, CancellationToken stop)
    {
        return ChangeAsync((List<TItem> items) =>
        {
            int at = items.FindIndex(isThatOne);
            if (at < 0)
            {
                items.Add(item);
                return;
            }

            items[at] = item;
        }, stop);
    }

    private async Task ChangeAsync(Action<List<TItem>> change, CancellationToken stop)
    {
        All = await shelf.ChangeAsync<List<TItem>>(name, (List<TItem>? before) =>
        {
            List<TItem> items = [.. before ?? []];
            change(items);
            return items;
        }, stop);
    }
}
