using HiveBot.Diaries;
using HiveBot.Talking;
using Microsoft.Extensions.DependencyInjection;

namespace HiveBot.Commands;

public sealed class CommandBook
{
    private readonly IServiceScopeFactory scopes;
    private readonly CommandRuleBook rules;
    private readonly Diary diary;
    private readonly BotWords words;

    public CommandBook(IServiceScopeFactory scopes, IEnumerable<CommandSet> sets, CommandRuleBook rules, Diary diary, BotWords words)
    {
        this.scopes = scopes;
        this.rules = rules;
        this.diary = diary;
        this.words = words;
        All = [.. sets.SelectMany(OwnCommand.In)];
        IGrouping<string, OwnCommand>? twice = All.GroupBy((OwnCommand command) => command.Name).FirstOrDefault((IGrouping<string, OwnCommand> same) => same.Count() > 1);
        if (twice is not null)
        {
            throw new InvalidOperationException($"There are two commands called /{twice.Key}.");
        }
    }

    public IReadOnlyList<OwnCommand> All { get; }

    public IReadOnlyList<OwnCommand> On => [.. All.Where((OwnCommand one) => rules.Of(one).IsOn)];

    public OwnCommand? Find(string name)
    {
        return All.FirstOrDefault((OwnCommand one) => one.Name == name);
    }

    public async Task<CommandAnswer> RunAsync(string name, IReadOnlyDictionary<string, object> given, Caller caller, Place place, CancellationToken stop)
    {
        if (Find(name) is not OwnCommand command)
        {
            return CommandAnswer.OnlyForYou(NoCommand(name));
        }

        return Refuse(rules.Of(command), caller, place) is string refusal
            ? CommandAnswer.OnlyForYou(refusal)
            : await RunAsync(command, given, new Talk(caller.Person, place), stop);
    }

    private static string NoCommand(string name)
    {
        return $"There is no command /{name}.";
    }

    private string? Refuse(CommandRule rule, Caller caller, Place place)
    {
        if (!rule.IsOn)
        {
            return NoCommand(rule.Name);
        }

        if (!rule.Allows(caller))
        {
            return rule.Who == WhoMayUse.OneRole ? BotWords.Fill(words.CommandNotForYourRole, rule.Role?.Name ?? string.Empty) : words.CommandNotForYou;
        }

        return rule.WorksIn(place) ? null : BotWords.Fill(words.CommandNotHere, string.Join(", ", rule.OnlyIn.Select((Place one) => one.Label)));
    }

    private async Task<CommandAnswer> RunAsync(OwnCommand command, IReadOnlyDictionary<string, object> given, Talk talk, CancellationToken stop)
    {
        await using AsyncServiceScope scope = scopes.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<CurrentTalk>().Is(talk);
        try
        {
            return await command.RunAsync(scope.ServiceProvider.GetRequiredService(command.Type), given, stop);
        }
        catch (CommandRefusedException refused)
        {
            return CommandAnswer.OnlyForYou(refused.Message);
        }
        catch (Exception problem) when (!stop.IsCancellationRequested)
        {
            DiaryEntry entry = new DiaryEntry(DiaryKind.WentWrong, $"/{command.Name}: {problem.Message}");
            await diary.WriteAsync(entry with { Place = talk.Place.Id, PlaceName = talk.Place.Label, Person = talk.Person.Name });
            return CommandAnswer.OnlyForYou(words.WentWrong);
        }
    }
}
