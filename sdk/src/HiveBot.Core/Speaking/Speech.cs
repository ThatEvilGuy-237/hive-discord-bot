using HiveBot.Ids;

namespace HiveBot.Speaking;

public sealed record Speech(string Text, AgentId Agent, MessageId? AnswerTo = null);
