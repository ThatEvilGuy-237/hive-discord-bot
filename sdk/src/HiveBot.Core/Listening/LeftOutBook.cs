namespace HiveBot.Listening;

public sealed class LeftOutBook(BotShelf shelf)
{
    private const string Name = "left-out";

    private IReadOnlySet<string> people = new HashSet<string>();

    public async Task OpenAsync(CancellationToken stop)
    {
        people = await shelf.ReadAsync<HashSet<string>>(Name, stop) ?? [];
    }

    public bool Has(string person)
    {
        return people.Contains(person);
    }

    public Task AddAsync(string person, CancellationToken stop)
    {
        return ChangeAsync((HashSet<string> known) => known.Add(person), stop);
    }

    public Task RemoveAsync(string person, CancellationToken stop)
    {
        return ChangeAsync((HashSet<string> known) => known.Remove(person), stop);
    }

    private async Task ChangeAsync(Action<HashSet<string>> change, CancellationToken stop)
    {
        people = await shelf.ChangeAsync<HashSet<string>>(Name, (HashSet<string>? known) =>
        {
            HashSet<string> next = [.. known ?? []];
            change(next);
            return next;
        }, stop);
    }
}
