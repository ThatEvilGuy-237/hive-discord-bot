namespace HiveBot.Host.Panel.Agents;

public sealed record ToolView(string Name, string About, bool ReadsOnly, IReadOnlyList<string> OnlyFor);
