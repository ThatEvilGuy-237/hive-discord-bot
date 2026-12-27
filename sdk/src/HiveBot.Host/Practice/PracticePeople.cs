using HiveBot.Context;
using HiveBot.Host.Panel;
using HiveBot.Ids;

namespace HiveBot.Host.Practice;

public static class PracticePeople
{
    public static IReadOnlyList<Person> People { get; } =
    [
        new Person(new PersonId("practice-mira"), "Mira"),
        new Person(new PersonId("practice-jeff"), "Jeff"),
        new Person(new PersonId("practice-kofi"), "Kofi"),
    ];

    public static Person? Find(string name)
    {
        return People.FirstOrDefault((Person person) => string.Equals(person.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    public static Person Get(string name)
    {
        return Find(name) ?? throw new PanelRefusedException("Nobody in the practice room is called that.");
    }

    public static Caller CallerOf(Person person)
    {
        return new Caller(person, true, []);
    }
}
