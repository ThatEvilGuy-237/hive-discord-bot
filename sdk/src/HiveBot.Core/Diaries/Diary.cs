using HiveBot.Storage;
using Microsoft.Extensions.Logging;

namespace HiveBot.Diaries;

public sealed class Diary(EngineStorage storage, TimeProvider time, ILogger<Diary> log) : IStore, IChanges
{
    private const string Name = "diary";
    private const int MostEntries = 1000;
    private const int LongestText = 300;

    private static readonly TimeSpan AtTheSameTime = TimeSpan.FromMinutes(10);

    private IReadOnlyList<DiaryEntry> all = [];

    public event Action? Changed;

    public IReadOnlyList<DiaryEntry> All => all;

    public async Task LoadAsync(CancellationToken stop)
    {
        all = await storage.ReadAsync<List<DiaryEntry>>(Name, stop) ?? [];
    }

    public async Task WriteAsync(DiaryEntry entry)
    {
        if (entry.Kind == DiaryKind.WentWrong)
        {
            log.LogWarning("{Text} {Place}", entry.Text, entry.PlaceName);
        }

        DiaryEntry written = entry with { At = time.GetUtcNow(), Text = entry.Text.Shorten(LongestText) };
        all = await storage.ChangeAsync<List<DiaryEntry>>(Name, (List<DiaryEntry>? known) => Add(known ?? [], written));
        Changed?.Invoke();
    }

    private static List<DiaryEntry> Add(List<DiaryEntry> known, DiaryEntry entry)
    {
        List<DiaryEntry> next = [.. known.TakeLast(MostEntries - 1)];
        DiaryEntry? last = next.LastOrDefault();
        if (last is not null && last.IsTheSameAs(entry) && entry.At - last.At < AtTheSameTime)
        {
            next[^1] = last with { At = entry.At, Times = last.Times + 1 };
            return next;
        }

        next.Add(entry with { Number = (last?.Number ?? 0) + 1 });
        return next;
    }
}
