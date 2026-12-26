using HiveBot.Talking;

namespace HiveBot.Commands;

public sealed record CommandRule(string Name)
{
    public bool IsOn { get; init; } = true;

    public WhoMayUse Who { get; init; }

    public Role? Role { get; init; }

    public IReadOnlyList<Place> OnlyIn { get; init; } = [];

    public bool Allows(Caller caller)
    {
        return Who == WhoMayUse.Everybody || caller.LooksAfterTheServer || (Who == WhoMayUse.OneRole && caller.Has(Role));
    }

    public bool WorksIn(Place place)
    {
        return OnlyIn.Count == 0 || place.Kind == PlaceKind.Practice || OnlyIn.Any((Place one) => one.Id == place.Id || one.Id == place.Parent);
    }
}
