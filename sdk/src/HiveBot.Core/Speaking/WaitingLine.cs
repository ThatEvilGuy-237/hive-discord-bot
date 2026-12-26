using HiveBot.Listening;

namespace HiveBot.Speaking;

public sealed record WaitingLine(HeardMessage Message, Wants Wants, IRoom Room);
