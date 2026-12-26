namespace HiveBot.Listening;

public sealed record HeardMessage(string Id, Place Place, Person From, string Text, bool IsForTheAgent, DateTimeOffset At);
