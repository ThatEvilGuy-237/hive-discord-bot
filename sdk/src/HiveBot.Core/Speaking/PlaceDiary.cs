using HiveBot.Diaries;
using HiveBot.Ids;
using Microsoft.Extensions.Logging;

namespace HiveBot.Speaking;

public sealed class PlaceDiary(Place place, Diary diary, ILogger log)
{
    public AgentId? Agent { get; set; }

    public Task WriteAsync(DiaryKind kind, string text, Person? person = null, Guid? run = null)
    {
        bool isBetweenTwo = place.IsPrivate && kind != DiaryKind.WentWrong;
        DiaryEntry entry = new DiaryEntry(kind, isBetweenTwo ? string.Empty : text);
        return diary.WriteAsync(entry with { Place = place.Id, PlaceName = place.Label, Agent = Agent, Person = person?.Name, Run = run });
    }

    public Task WriteAsync(Exception problem)
    {
        log.LogError(problem, "Something went wrong in {Place}.", place.Name);
        return WriteAsync(DiaryKind.WentWrong, problem.Message);
    }
}
