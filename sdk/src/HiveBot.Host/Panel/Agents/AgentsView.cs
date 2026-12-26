namespace HiveBot.Host.Panel.Agents;

public sealed record AgentsView(IReadOnlyList<AgentCard> Agents, string? HiveHost);
