using HiveBot.Context;
using HiveBot.Host.Panel;

namespace HiveBot.Host.Practice;

public static class PracticePeople
{
    public static IReadOnlyList<Person> People { get; } =
    [
        new Person("practice-mira", "Mira"),
        new Person("practice-jeff", "Jeff"),
        new Person("practice-kofi", "Kofi"),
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
