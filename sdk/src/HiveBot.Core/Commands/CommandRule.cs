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
        if (Who == WhoMayUse.Everybody || caller.LooksAfterTheServer)
        {
            return true;
        }

        return Who == WhoMayUse.OneRole && caller.Has(Role);
    }

    public bool WorksIn(Place place)
    {
        if (OnlyIn.Count == 0 || place.Kind == PlaceKind.Practice)
        {
            return true;
        }

        return OnlyIn.Any((Place allowed) => allowed.Id == place.Id || allowed.Id == place.Parent);
    }
}
