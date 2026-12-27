using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Panel.Agents;

namespace HiveBot.Host.Panel.Choices;

public sealed record AvailableChoices(IReadOnlyList<ServerCard> Servers, IReadOnlyList<AgentCard> Agents);
