using HiveBot.Ids;

namespace HiveBot.Speaking;

public sealed class JoinInTimer(BotTiming timing)
{
    private DateTimeOffset? firstMessageAt;
    private DateTimeOffset lastMessageAt;
    private DateTimeOffset? spokeAt;
    private DateTimeOffset? joinedAt;
    private DateTimeOffset? saidNothingAt;
    private PersonId? spokeWith;
    private int messages;

    public bool IsStillInTalk { get; private set; }

    public DateTimeOffset? NextCheck
    {
        get
        {
            if (firstMessageAt is null)
            {
                return null;
            }

            DateTimeOffset latest = firstMessageAt.Value + timing.LongestPause;
            if (IsStillInTalk)
            {
                return Earliest(lastMessageAt + timing.ShortPause, latest);
            }

            if (KeepsQuiet())
            {
                return null;
            }

            bool nobodyPauses = messages >= timing.MessagesWithoutPause;
            return nobodyPauses ? lastMessageAt : Earliest(lastMessageAt + timing.Pause, latest);
        }
    }

    public void AddMessage(PersonId from, DateTimeOffset heardAt)
    {
        DateTimeOffset at = heardAt < spokeAt ? spokeAt.Value : heardAt;
        firstMessageAt ??= at;
        lastMessageAt = at;
        messages += 1;
        IsStillInTalk = IsStillInTalk || GoesOnTalking(from, at);
    }

    public void AgentSpoke(PersonId with, bool byItself, DateTimeOffset now)
    {
        spokeAt = now;
        spokeWith = with;
        joinedAt = byItself ? now : joinedAt;
        Reset();
    }

    public void AgentSaidNothing(DateTimeOffset now)
    {
        saidNothingAt = now;
        Reset();
    }

    public void Reset()
    {
        firstMessageAt = null;
        messages = 0;
        IsStillInTalk = false;
    }

    private static DateTimeOffset Earliest(DateTimeOffset first, DateTimeOffset second)
    {
        return first < second ? first : second;
    }

    private bool GoesOnTalking(PersonId from, DateTimeOffset at)
    {
        if (spokeAt is null || from != spokeWith)
        {
            return false;
        }

        return at - spokeAt.Value < timing.StillInTalk;
    }

    private bool KeepsQuiet()
    {
        return IsWithin(timing.QuietAfterJoining, joinedAt) || IsWithin(timing.QuietAfterNothing, saidNothingAt);
    }

    private bool IsWithin(TimeSpan quiet, DateTimeOffset? since)
    {
        return since is not null && lastMessageAt < since.Value + quiet;
    }
}
