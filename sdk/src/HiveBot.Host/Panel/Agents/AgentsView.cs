namespace HiveBot.Host.Panel.Agents;

public sealed record AgentsView(IReadOnlyList<AgentCard> Agents, IReadOnlyList<ToolView> Tools, IReadOnlyList<CommandView> Commands, string? HiveHost);
