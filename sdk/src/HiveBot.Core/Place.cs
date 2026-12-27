using System.Text.Json.Serialization;
using HiveBot.Settings;

namespace HiveBot;

public sealed record Place(string Id, string Name, PlaceKind Kind) : IPickable
{
    public string? Parent { get; init; }

    public string? Server { get; init; }

    public IReadOnlyList<string> HeardBy { get; init; } = [];

    [JsonIgnore]
    public bool IsPrivate => Kind == PlaceKind.Private;

    [JsonIgnore]
    public string Label => Kind switch
    {
        PlaceKind.Private => "in private",
        PlaceKind.Practice => "practice room",
        _ => $"#{Name}",
    };
}
