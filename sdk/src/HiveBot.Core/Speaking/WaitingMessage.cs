using HiveBot.Listening;

namespace HiveBot.Speaking;

public sealed record WaitingMessage(HeardMessage Message, Wants Wants, IRoom Room);
