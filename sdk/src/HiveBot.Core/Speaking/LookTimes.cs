namespace HiveBot.Speaking;

public sealed class LookTimes(BotTiming timing)
{
    private DateTimeOffset? firstLine;
    private DateTimeOffset lastLine;
    private DateTimeOffset? spoke;
    private DateTimeOffset? joined;
    private DateTimeOffset? looked;
    private string? spokeWith;
    private int lines;

    public bool IsStillInTalk { get; private set; }

    public DateTimeOffset? Next
    {
        get
        {
            if (firstLine is not DateTimeOffset first)
            {
                return null;
            }

            DateTimeOffset latest = first + timing.LongestPause;
            if (IsStillInTalk)
            {
                return Earliest(lastLine + timing.ShortPause, latest);
            }

            if (lastLine < joined + timing.QuietAfterJoining || lastLine < looked + timing.QuietAfterNothing)
            {
                return null;
            }

            return lines >= timing.MessagesWithoutPause ? lastLine : Earliest(lastLine + timing.Pause, latest);
        }
    }

    public void Hears(string from, DateTimeOffset heardAt)
    {
        DateTimeOffset counted = heardAt < spoke ? spoke.Value : heardAt;
        firstLine ??= counted;
        lastLine = counted;
        lines += 1;
        IsStillInTalk = IsStillInTalk || (from == spokeWith && counted - spoke < timing.StillInTalk);
    }

    public void Speaks(string with, bool byItself, DateTimeOffset now)
    {
        spoke = now;
        spokeWith = with;
        joined = byItself ? now : joined;
        BeginAgain();
    }

    public void SaysNothing(DateTimeOffset now)
    {
        looked = now;
        BeginAgain();
    }

    public void BeginAgain()
    {
        firstLine = null;
        lines = 0;
        IsStillInTalk = false;
    }

    private static DateTimeOffset Earliest(DateTimeOffset first, DateTimeOffset second)
    {
        return first < second ? first : second;
    }
}
