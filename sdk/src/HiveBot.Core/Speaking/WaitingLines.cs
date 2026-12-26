using HiveBot.Listening;

namespace HiveBot.Speaking;

public sealed class WaitingLines
{
    private readonly List<WaitingLine> lines = [];

    public IEnumerable<WaitingLine> Asking => lines.Where((WaitingLine line) => line.Wants == Wants.AnAnswer);

    public void Add(WaitingLine line)
    {
        lines.Add(line);
    }

    public void Clear()
    {
        lines.Clear();
    }

    public Turn? TakeEverything()
    {
        return lines.Count == 0 ? null : TakeUpTo(lines.Count - 1);
    }

    public Turn? TakeTurn()
    {
        int at = lines.FindIndex((WaitingLine line) => line.Wants == Wants.AnAnswer);
        if (at < 0)
        {
            at = lines.FindLastIndex((WaitingLine line) => line.Wants == Wants.OneAnswerForAll);
            return at < 0 ? null : TakeUpTo(at);
        }

        string person = lines[at].Message.From.Id;
        int other = lines.FindIndex(at, (WaitingLine line) => line.Wants == Wants.AnAnswer && line.Message.From.Id != person);
        int end = other < 0 ? lines.Count : other;
        return TakeUpTo(lines.FindLastIndex(end - 1, end - at, (WaitingLine line) => line.Wants == Wants.AnAnswer));
    }

    public IReadOnlyList<HeardMessage> TakePlain()
    {
        int wanted = lines.FindIndex((WaitingLine line) => line.Wants != Wants.Nothing);
        int plain = wanted < 0 ? lines.Count : wanted;
        IReadOnlyList<HeardMessage> taken = [.. lines.Take(plain).Select((WaitingLine line) => line.Message)];
        lines.RemoveRange(0, plain);
        return taken;
    }

    private Turn TakeUpTo(int at)
    {
        Turn turn = new Turn([.. lines.Take(at).Select((WaitingLine line) => line.Message)], lines[at]);
        lines.RemoveRange(0, at + 1);
        return turn;
    }
}
