using HiveBot.Hive;

namespace HiveBot.Host.Panel.Agents;

public sealed record NewAgentBody(string? DisplayName, string? Instructions, WayToRemember? Remembers, bool KnowsPeople, bool Careful, string? Face);
