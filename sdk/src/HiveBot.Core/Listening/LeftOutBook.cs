namespace HiveBot.Listening;

public sealed class LeftOutBook(EngineShelf shelf) : IBook
{
    private readonly ShelfList<string> people = new ShelfList<string>(shelf, "left-out");

    public Task OpenAsync(CancellationToken stop)
    {
        return people.OpenAsync(stop);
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
