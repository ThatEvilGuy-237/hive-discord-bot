using HiveBot.Ids;

namespace HiveBot.Diaries;

public sealed record DiaryEntry(DiaryKind Kind, string Text)
{
    public long Number { get; init; }

    public DateTimeOffset At { get; init; }

    public PlaceId? Place { get; init; }

    public string? PlaceName { get; init; }

    public AgentId? Agent { get; init; }

    public string? Person { get; init; }

    public Guid? Run { get; init; }

    public int Times { get; init; } = 1;

    public bool IsTheSameAs(DiaryEntry other)
    {
        bool mayHappenAgain = Kind is DiaryKind.WentWrong or DiaryKind.Away or DiaryKind.Connected;
        return mayHappenAgain && Kind == other.Kind && Text == other.Text && Place == other.Place;
    }
}
