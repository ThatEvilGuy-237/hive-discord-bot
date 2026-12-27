using HiveBot.Ids;
using HiveBot.Storage;

namespace HiveBot.Listening;

public sealed class OptedOutPeople(EngineStorage storage) : IStore
{
    private readonly StoredList<PersonId> people = new StoredList<PersonId>(storage, "left-out");

    public Task LoadAsync(CancellationToken stop)
    {
        return people.LoadAsync(stop);
    }

    public bool Has(PersonId person)
    {
        return people.All.Contains(person);
    }

    public Task AddAsync(PersonId person, CancellationToken stop)
    {
        return people.PutAsync(person, (PersonId known) => known == person, stop);
    }

    public Task RemoveAsync(PersonId person, CancellationToken stop)
    {
        return people.RemoveAsync((PersonId known) => known == person, stop);
    }
}
