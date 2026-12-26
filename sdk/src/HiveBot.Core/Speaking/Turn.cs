using HiveBot.Listening;

namespace HiveBot.Speaking;

public sealed record Turn(IReadOnlyList<HeardMessage> Before, WaitingLine Asked);
