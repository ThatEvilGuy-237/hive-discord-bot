namespace HiveBot.Host.Panel.Agents;

public sealed record NewAgentBody(string? DisplayName, string? Instructions, string? Remembers, bool KnowsPeople, bool Careful, string? Face);
