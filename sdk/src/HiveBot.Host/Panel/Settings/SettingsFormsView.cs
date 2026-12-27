using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Panel.Agents;

namespace HiveBot.Host.Panel.Settings;

public sealed record SettingsFormsView(
    IReadOnlyList<SettingsCard> All,
    IReadOnlyList<ServerCard> Servers,
    IReadOnlyList<AgentCard> Agents);
