using HiveBot.Context;
using HiveBot.Diaries;
using HiveBot.Texts;
using Microsoft.Extensions.DependencyInjection;

namespace HiveBot.Commands;

public sealed class CommandRegistry
{
    private readonly IServiceScopeFactory scopes;
    private readonly CommandRuleStore rules;
    private readonly Diary diary;
    private readonly BotWords words;

    public CommandRegistry(IServiceScopeFactory scopes, IEnumerable<CommandSet> sets, CommandRuleStore rules, Diary diary, BotWords words)
    {
        this.scopes = scopes;
        this.rules = rules;
        this.diary = diary;
        this.words = words;
        All = [.. sets.SelectMany(CommandInfo.ReadAll)];
        string? twice = SameName.FindIn(All.Select((CommandInfo command) => command.Name));
        if (twice is not null)
        {
            throw new InvalidOperationException($"There are two commands called /{twice}.");
        }
    }

    public IReadOnlyList<CommandInfo> All { get; }

    public IReadOnlyList<CommandInfo> On => [.. All.Where((CommandInfo command) => rules.Of(command).IsOn)];

    public CommandInfo? Find(string name)
    {
        return All.FirstOrDefault((CommandInfo command) => command.Name == name);
    }

    public async Task<CommandAnswer> RunAsync(
        string name,
        IReadOnlyDictionary<string, object> given,
        Caller caller,
        Place place,
        CancellationToken stop)
    {
        CommandInfo? command = Find(name);
        if (command is null)
        {
            return CommandAnswer.OnlyForYou(SayThereIsNone(name));
        }

        string? refusal = FindRefusal(rules.Of(command), caller, place);
        if (refusal is not null)
        {
            return CommandAnswer.OnlyForYou(refusal);
        }

        Talk talk = new Talk(caller.Person, place);
        return await RunAsync(command, given, talk, stop);
    }

    private static string SayThereIsNone(string name)
    {
        return $"There is no command /{name}.";
    }

    private string? FindRefusal(CommandRule rule, Caller caller, Place place)
    {
        if (!rule.IsOn)
        {
            return SayThereIsNone(rule.Name);
        }

        if (!rule.Allows(caller))
        {
            return SayForWhomItIs(rule);
        }

        return rule.WorksIn(place) ? null : SayWhereItWorks(rule);
    }

    private string SayForWhomItIs(CommandRule rule)
    {
        return rule.Role is null ? words.CommandNotForYou : words.CommandNotForYourRole.Fill(Mark.Name, rule.Role.Name);
    }

    private string SayWhereItWorks(CommandRule rule)
    {
        IEnumerable<string> places = rule.OnlyIn.Select((Place place) => place.Label);
        return words.CommandNotHere.Fill(Mark.Name, string.Join(", ", places));
    }

    private async Task<CommandAnswer> RunAsync(CommandInfo command, IReadOnlyDictionary<string, object> given, Talk talk, CancellationToken stop)
    {
        await using AsyncServiceScope scope = scopes.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<CurrentTalk>().Set(talk);
        try
        {
            object owner = scope.ServiceProvider.GetRequiredService(command.Type);
            return await command.RunAsync(owner, given, stop);
        }
        catch (CommandRefusedException refused)
        {
            return CommandAnswer.OnlyForYou(refused.Message);
        }
        catch (Exception problem) when (!stop.IsCancellationRequested)
        {
            await WriteDownAsync(command, problem, talk);
            return CommandAnswer.OnlyForYou(words.WentWrong);
        }
    }

    private Task WriteDownAsync(CommandInfo command, Exception problem, Talk talk)
    {
        DiaryEntry entry = new DiaryEntry(DiaryKind.WentWrong, $"/{command.Name}: {problem.Message}");
        return diary.WriteAsync(entry with { Place = talk.Place.Id, PlaceName = talk.Place.Label, Person = talk.Person.Name });
    }
}
