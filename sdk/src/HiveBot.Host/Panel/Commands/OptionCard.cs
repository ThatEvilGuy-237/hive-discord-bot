using HiveBot.Commands;

namespace HiveBot.Host.Panel.Commands;

public sealed record OptionCard(
    string Name,
    string About,
    OptionKind Kind,
    bool IsNeeded,
    string? Usual,
    IReadOnlyList<string> Choices)
{
    public static OptionCard Of(OptionInfo option)
    {
        return new OptionCard(option.Name, option.About, option.Kind, option.IsNeeded, option.Usual, option.Choices);
    }
}
