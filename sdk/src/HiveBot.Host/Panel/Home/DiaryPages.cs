using HiveBot.Diaries;
using HiveBot.Hive;

namespace HiveBot.Host.Panel.Home;

public sealed class DiaryPages(Diary diary, KnownAgents agents, TimeProvider time)
{
    private static readonly TimeSpan ADay = TimeSpan.FromDays(1);

    public CountsView CountToday()
    {
        DateTimeOffset yesterday = time.GetUtcNow() - ADay;
        IReadOnlyList<DiaryEntry> today = [.. diary.All.Where((DiaryEntry entry) => entry.At > yesterday)];
        return new CountsView(Count(today, DiaryKind.Answered), Count(today, DiaryKind.JoinedIn), Count(today, DiaryKind.WentWrong));
    }

    public IReadOnlyList<DiaryView> ReadLatest(int most)
    {
        return ReadBefore(long.MaxValue, most);
    }

    public IReadOnlyList<DiaryView> ReadBefore(long number, int most)
    {
        IEnumerable<DiaryEntry> newestFirst = diary.All.Reverse();
        return [.. newestFirst.Where((DiaryEntry entry) => entry.Number < number).Take(most).Select(Describe)];
    }

    private static int Count(IReadOnlyList<DiaryEntry> entries, DiaryKind kind)
    {
        return entries.Where((DiaryEntry entry) => entry.Kind == kind).Sum((DiaryEntry entry) => entry.Times);
    }

    private DiaryView Describe(DiaryEntry entry)
    {
        string? agent = entry.Agent is null ? null : agents.NameOf(entry.Agent);
        return new DiaryView(
            entry.Number,
            entry.At,
            entry.Kind,
            entry.Text,
            entry.Place,
            entry.PlaceName,
            agent,
            entry.Person,
            entry.Times,
            PageOf(entry));
    }

    private string? PageOf(DiaryEntry entry)
    {
        if (entry.Agent is null || entry.Run is null)
        {
            return null;
        }

        return agents.PageOf(entry.Agent, entry.Run.Value);
    }
}
