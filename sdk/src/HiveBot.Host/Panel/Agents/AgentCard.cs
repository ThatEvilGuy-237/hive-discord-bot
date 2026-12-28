namespace HiveBot.Host.Panel.Agents;

public sealed record AgentCard(
    string Name,
    string DisplayName,
    string? Remembers,
    bool KnowsPeople,
    bool AsksFirst,
    string? Problem,
    string? Page,
    string? Picture,
    IReadOnlyList<AgentChannel> Channels);
