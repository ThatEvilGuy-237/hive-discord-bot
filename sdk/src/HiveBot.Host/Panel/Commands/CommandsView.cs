using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Panel.Agents;

namespace HiveBot.Host.Panel.Commands;

public sealed record CommandsView(
    IReadOnlyList<CommandCard> Commands,
    IReadOnlyList<ToolCard> Tools,
    IReadOnlyList<ServerCard> Servers,
    IReadOnlyList<AgentCard> Agents);
