using HiveBot.Texts;

namespace HiveBot.Speaking;

public sealed class PlaceNotes(Place place, Manners manners)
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
        return TextFiles.Read(why == WhyItSpeaks.StillInTalk ? "still-in-talk" : "something-to-add");
    }

    private bool HasToSayWhere(DateTimeOffset now)
    {
        return toldWhereAt is null || now - toldWhereAt >= manners.SayWhereAgain;
    }

    private string SayWhere()
    {
        string text = TextFiles.Read(place.IsPrivate ? "where-in-private" : "where-in-a-channel");
        return text.Fill("place", place.Name);
    }
}
