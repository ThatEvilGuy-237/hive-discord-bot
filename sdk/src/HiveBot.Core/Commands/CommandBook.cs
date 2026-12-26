using HiveBot.Diaries;
using HiveBot.Talking;
using Microsoft.Extensions.DependencyInjection;

namespace HiveBot.Commands;

public sealed class CommandBook
{
    private readonly IServiceScopeFactory scopes;
    private readonly Diary diary;
    private readonly BotWords words;

    public CommandBook(IServiceScopeFactory scopes, IEnumerable<CommandSet> sets, Diary diary, BotWords words)
    {
        this.scopes = scopes;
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

    public async Task<CommandAnswer> RunAsync(string name, IReadOnlyDictionary<string, object> given, Talk talk, CancellationToken stop)
    {
        OwnCommand? command = All.FirstOrDefault((OwnCommand one) => one.Name == name);
        if (command is null)
        {
            return CommandAnswer.OnlyForYou($"There is no command /{name}.");
        }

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
            DiaryEntry entry = new DiaryEntry(DiaryKind.WentWrong, $"/{name}: {problem.Message}");
            await diary.WriteAsync(entry with { Place = talk.Place.Id, PlaceName = talk.Place.Label, Person = talk.Person.Name });
            return CommandAnswer.OnlyForYou(words.WentWrong);
        }
    }
}
