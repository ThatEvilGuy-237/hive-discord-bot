using HiveBot.Texts;

namespace HiveBot.Speaking;

public sealed class PlaceNotes(Place place, Manners manners)
{
    private DateTimeOffset? toldAt;

    public string? For(WhyItSpeaks why, DateTimeOffset now)
    {
        List<string> notes = [];
        if (toldAt is null || now - toldAt >= manners.SayWhereAgain)
        {
            toldAt = now;
            notes.Add(TextFiles.Read(place.IsPrivate ? "where-in-private" : "where-in-a-channel").Replace("{place}", place.Name, StringComparison.Ordinal));
        }

        switch (why)
        {
            case WhyItSpeaks.HasSomethingToAdd:
                notes.Add(TextFiles.Read("something-to-add"));
                break;
            case WhyItSpeaks.StillInTalk:
                notes.Add(TextFiles.Read("still-in-talk"));
                break;
        }

        return notes.Count == 0 ? null : string.Join("\n\n", notes);
    }
}
