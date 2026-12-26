namespace HiveBot.Speaking;

public sealed class LookTimes(Manners manners)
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

            DateTimeOffset latest = first + manners.LongestPause;
            if (IsStillInTalk)
            {
                return Earliest(lastLine + manners.ShortPause, latest);
            }

            if (lastLine < joined + manners.QuietAfterJoining || lastLine < looked + manners.QuietAfterNothing)
            {
                return null;
            }

            return lines >= manners.LinesWithoutPause ? lastLine : Earliest(lastLine + manners.Pause, latest);
        }
    }

    public void Hears(string from, DateTimeOffset heardAt)
    {
        DateTimeOffset counted = heardAt < spoke ? spoke.Value : heardAt;
        firstLine ??= counted;
        lastLine = counted;
        lines += 1;
        IsStillInTalk = IsStillInTalk || (from == spokeWith && counted - spoke < manners.StillInTalk);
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
