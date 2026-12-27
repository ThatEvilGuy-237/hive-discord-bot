namespace HiveBot.Listening;

public sealed class OptedOutPeople(EngineStorage storage) : IStore
{
    private readonly StoredList<string> people = new StoredList<string>(storage, "left-out");

    public Task LoadAsync(CancellationToken stop)
    {
        return people.LoadAsync(stop);
    }

    public bool Has(string person)
    {
        return people.All.Contains(person);
    }

    public Task AddAsync(string person, CancellationToken stop)
    {
        return people.PutAsync(person, (string known) => known == person, stop);
    }

    public Task RemoveAsync(string person, CancellationToken stop)
    {
        return people.RemoveAsync((string known) => known == person, stop);
    }
}
