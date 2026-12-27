using System.Text.Json;
using HiveBot.Ids;

namespace HiveBot.Host.Panel.Commands;

public sealed record CommandBody(
    bool IsOn,
    WhoMayUse Who,
    RoleId? Role,
    IReadOnlyList<PlaceId>? OnlyIn,
    IReadOnlyDictionary<string, JsonElement>? Settings);
