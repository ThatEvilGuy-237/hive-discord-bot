using HiveBot.Listening;

namespace HiveBot.Hive;

public sealed record AgentAsk(string Agent, HeardMessage Message, string? Note);
