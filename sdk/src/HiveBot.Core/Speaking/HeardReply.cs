using HiveBot.Hive;

namespace HiveBot.Speaking;

public sealed record HeardReply(AgentReply Reply, WaitingLine Asked, bool ByItself);
