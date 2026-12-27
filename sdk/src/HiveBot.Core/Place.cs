using System.Text.Json.Serialization;
using HiveBot.Ids;
using HiveBot.Settings;

namespace HiveBot;

public sealed record Place(PlaceId Id, string Name, PlaceKind Kind) : IPickable
{
    public PlaceId? Parent { get; init; }

    public ServerId? Server { get; init; }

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

    string IPickable.Id => Id.Text;
}
