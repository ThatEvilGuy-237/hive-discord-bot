using HiveBot.Texts;

namespace HiveBot.Speaking;

public sealed class AgentNotes(Place place, BotTiming timing)
{
    private DateTimeOffset? toldWhereAt;

    public string? Write(WhyItSpeaks why, DateTimeOffset now)
    {
        List<string> notes = [];
        if (HasToSayWhere(now))
        {
            toldWhereAt = now;
            notes.Add(SayWhere());
        }

        if (why != WhyItSpeaks.Asked)
        {
            notes.Add(SayWhy(why));
        }

        return notes.Count == 0 ? null : string.Join("\n\n", notes);
    }

    private static string SayWhy(WhyItSpeaks why)
    {
        TextFile file = why == WhyItSpeaks.StillInTalk ? TextFile.StillInTalk : TextFile.SomethingToAdd;
        return TextFiles.Read(file).Fill(Mark.Silence, SilentAnswer.Words);
    }

    private bool HasToSayWhere(DateTimeOffset now)
    {
        return toldWhereAt is null || now - toldWhereAt >= timing.SayWhereAgain;
    }

    private string SayWhere()
    {
        TextFile file = place.IsPrivate ? TextFile.WhereInPrivate : TextFile.WhereInAChannel;
        return TextFiles.Read(file).Fill(Mark.Place, place.Name);
    }
}
