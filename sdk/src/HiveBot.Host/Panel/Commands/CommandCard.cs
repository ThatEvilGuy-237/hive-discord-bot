using HiveBot.Host.Panel.Fields;

namespace HiveBot.Host.Panel.Commands;

public sealed record CommandCard(
    string Name,
    string About,
    bool IsOn,
    bool IsAlwaysThere,
    bool IsOnlyForYou,
    WhoMayUse Who,
    PickCard? Role,
    IReadOnlyList<PickCard> OnlyIn)
{
    public IReadOnlyList<OptionCard> Options { get; init; } = [];

    public IReadOnlyList<FieldView> Settings { get; init; } = [];
}
