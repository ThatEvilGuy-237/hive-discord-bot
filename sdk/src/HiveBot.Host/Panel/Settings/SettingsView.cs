using HiveBot.DiscordNet.Connection;
using HiveBot.Host.Connections;
using HiveBot.Questions;

namespace HiveBot.Host.Panel.Settings;

public sealed record SettingsView(
    bool HasToken,
    BotCard? Bot,
    DiscordState Discord,
    HiveState Hive,
    string? HiveAddress,
    bool OwnFaces,
    bool AsksFirst,
    AnswerRule Answers,
    IReadOnlyList<RoleChoice> Roles);
