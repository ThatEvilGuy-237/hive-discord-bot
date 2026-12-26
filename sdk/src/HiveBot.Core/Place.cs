namespace HiveBot;

public sealed record Place(string Id, string Name, PlaceKind Kind)
{
    public string? Parent { get; init; }

    public string? Server { get; init; }

    public IReadOnlyList<string> HeardBy { get; init; } = [];

    public bool IsPrivate => Kind == PlaceKind.Private;
}
