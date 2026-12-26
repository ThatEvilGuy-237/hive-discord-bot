namespace HiveBot;

public sealed record Place(string Id, string Name, PlaceKind Kind)
{
    public string? Parent { get; init; }

    public string? Server { get; init; }

    public IReadOnlyList<string> HeardBy { get; init; } = [];

    public bool IsPrivate => Kind == PlaceKind.Private;

    public string Label => Kind switch
    {
        PlaceKind.Private => "in private",
        PlaceKind.Practice => "practice room",
        _ => $"#{Name}",
    };
}
