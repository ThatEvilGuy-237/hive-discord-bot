using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Panel.Agents;

namespace HiveBot.Host.Panel.Around;

public sealed record AroundCards(IReadOnlyList<ServerCard> Servers, IReadOnlyList<AgentCard> Agents);
