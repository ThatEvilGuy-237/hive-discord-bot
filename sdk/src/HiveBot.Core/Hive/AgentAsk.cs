using HiveBot.Ids;
using HiveBot.Listening;

namespace HiveBot.Hive;

public sealed record AgentAsk(AgentId Agent, HeardMessage Message, string? Note);
