using HiveBot.Hive;

namespace HiveBot.Speaking;

public sealed record ReplyToSay(AgentReply Reply, WaitingMessage Asked, bool ByItself);
