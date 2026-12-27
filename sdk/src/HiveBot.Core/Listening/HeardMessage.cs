using HiveBot.Ids;

namespace HiveBot.Listening;

public sealed record HeardMessage(Place Place, Person From, string Text, bool IsForTheAgent, DateTimeOffset At)
{
    public MessageId? Id { get; init; }
}
