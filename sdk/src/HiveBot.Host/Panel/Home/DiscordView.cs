using HiveBot.DiscordNet.Connection;

namespace HiveBot.Host.Panel.Home;

public sealed record DiscordView(
    DiscordStatus Status,
    string? Problem,
    string? Name,
    string? PictureUrl,
    string? InviteLink,
    string? SettingsLink,
    int Servers);
