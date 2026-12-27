using HiveBot.Commands;
using HiveBot.Context;

namespace HiveBot.Host.Practice;

public sealed class PracticeCommands(PracticeRoom room, CommandRegistry commands)
{
    public bool TryStarting(Person person, string words)
    {
        TypedCommand? command = TypedCommand.Read(words, commands.All);
        if (command is null)
        {
            return false;
        }

        room.Add(new PracticeLine(person.Name, words));
        _ = Task.Run(() => RunAsync(command, person));
        return true;
    }

    private async Task RunAsync(TypedCommand command, Person person)
    {
        Caller caller = PracticePeople.CallerOf(person);
        CommandAnswer answer;
        using (room.ShowTyping())
        {
            answer = await commands.RunAsync(command.Name, ReadPeople(command), caller, PracticeRoom.Place, CancellationToken.None);
        }

        room.Add(new PracticeLine($"/{command.Name}", answer.Text) with { IsAgent = true, IsCommand = true, IsOnlyForYou = answer.IsOnlyForYou });
    }

    private Dictionary<string, object> ReadPeople(TypedCommand command)
    {
        Dictionary<string, object> given = new Dictionary<string, object>(command.Given);
        IReadOnlyList<OptionInfo> options = commands.Find(command.Name)?.Options ?? [];
        foreach (OptionInfo option in options.Where((OptionInfo option) => option.Kind == OptionKind.Person))
        {
            string name = given.GetValueOrDefault(option.Name)?.ToString() ?? string.Empty;
            Person? person = PracticePeople.Find(name.TrimStart('@'));
            if (person is not null)
            {
                given[option.Name] = person;
            }
        }

        return given;
    }
}
