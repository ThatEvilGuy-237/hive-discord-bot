namespace HiveBot.Speaking;

public sealed class WaitingMessages
{
    private const int None = -1;

    private readonly List<WaitingMessage> messages = [];

    public IEnumerable<WaitingMessage> Asking => messages.Where(IsAsking);

    public void Add(WaitingMessage message)
    {
        messages.Add(message);
    }

    public void Clear()
    {
        messages.Clear();
    }

    public Turn? TakeEverything()
    {
        return messages.Count == 0 ? null : TakeUpTo(messages.Count - 1);
    }

    public Turn? TakeNextTurn()
    {
        int firstAsking = messages.FindIndex(IsAsking);
        if (firstAsking == None)
        {
            return TakeUpTo(messages.FindLastIndex(IsForAll));
        }

        return TakeUpTo(FindLastOfTheSamePerson(firstAsking));
    }

    public IReadOnlyList<WaitingMessage> TakeOverheard()
    {
        IReadOnlyList<WaitingMessage> overheard = [.. messages.TakeWhile(IsOverheard)];
        messages.RemoveRange(0, overheard.Count);
        return overheard;
    }

    private static bool IsAsking(WaitingMessage message)
    {
        return message.Wants == Wants.AnAnswer;
    }

    private static bool IsForAll(WaitingMessage message)
    {
        return message.Wants == Wants.OneAnswerForAll;
    }

    private static bool IsOverheard(WaitingMessage message)
    {
        return message.Wants == Wants.Nothing;
    }

    private int FindLastOfTheSamePerson(int firstAsking)
    {
        Person person = messages[firstAsking].Message.From;
        int last = firstAsking;
        for (int at = firstAsking; at < messages.Count; at += 1)
        {
            WaitingMessage message = messages[at];
            if (!IsAsking(message))
            {
                continue;
            }

            if (message.Message.From.Id != person.Id)
            {
                break;
            }

            last = at;
        }

        return last;
    }

    private Turn? TakeUpTo(int last)
    {
        if (last == None)
        {
            return null;
        }

        Turn turn = new Turn([.. messages.Take(last)], messages[last]);
        messages.RemoveRange(0, last + 1);
        return turn;
    }
}
