using System.Text.Json.Serialization;

namespace PretendDiscord.Payloads;

public sealed record CommandPayload(
    string Name,
    string? Description = null,
    IReadOnlyList<OptionPayload>? Options = null,
    int? Type = null,
    string? Id = null,
    string? ApplicationId = null,
    string? Version = null,
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] ulong? DefaultMemberPermissions = null);
