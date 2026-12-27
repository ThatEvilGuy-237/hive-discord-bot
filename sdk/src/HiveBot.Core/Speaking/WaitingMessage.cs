using HiveBot.Ids;
using HiveBot.Listening;

namespace HiveBot.Speaking;

public sealed record WaitingMessage(HeardMessage Message, AgentId Agent, Wants Wants, IRoom Room);
