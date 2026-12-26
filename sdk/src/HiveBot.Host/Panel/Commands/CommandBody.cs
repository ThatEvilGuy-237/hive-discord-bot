using System.Text.Json;

namespace HiveBot.Host.Panel.Commands;

public sealed record CommandBody(
    bool IsOn,
    WhoMayUse Who,
    string? Role,
    IReadOnlyList<string>? OnlyIn,
    IReadOnlyDictionary<string, JsonElement>? Settings);
