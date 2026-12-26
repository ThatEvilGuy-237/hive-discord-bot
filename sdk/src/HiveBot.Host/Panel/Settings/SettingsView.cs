using HiveBot.DiscordNet.Lines;
using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Connections;
using HiveBot.Questions;

namespace HiveBot.Host.Panel.Settings;

public sealed record SettingsView(
    bool HasToken, BotCard? Bot, DiscordState Discord, HiveState Hive, string? HiveAddress, bool OwnFaces, AnswerRule Answers, IReadOnlyList<RoleChoice> Roles);
