using Microsoft.Extensions.Logging;

namespace HiveBot.Diaries;

public sealed class Diary(BotShelf shelf, TimeProvider time, ILogger<Diary> log)
{
    private const string Name = "diary";
    private const int EntriesAtMost = 1000;
    private const int LongestText = 300;

    private static readonly TimeSpan AtTheSameTime = TimeSpan.FromMinutes(10);

    private IReadOnlyList<DiaryEntry> all = [];

    public event Action? Changed;

    public IReadOnlyList<DiaryEntry> All => all;

    public async Task OpenAsync(CancellationToken stop)
    {
        all = await shelf.ReadAsync<List<DiaryEntry>>(Name, stop) ?? [];
    }

    public async Task WriteAsync(DiaryEntry entry)
    {
        if (entry.Kind == DiaryKind.WentWrong)
        {
            log.LogWarning("{Text} {Place}", entry.Text, entry.PlaceName);
        }

        string text = entry.Text.Length <= LongestText ? entry.Text : entry.Text[..LongestText] + "…";
        DiaryEntry written = entry with { At = time.GetUtcNow(), Text = text };
        all = await shelf.ChangeAsync<List<DiaryEntry>>(Name, (List<DiaryEntry>? known) => Add(known ?? [], written));
        Changed?.Invoke();
    }

    private static List<DiaryEntry> Add(List<DiaryEntry> known, DiaryEntry entry)
    {
        List<DiaryEntry> next = [.. known.TakeLast(EntriesAtMost - 1)];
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
