using HiveBot.Commands;

namespace HiveBot.Host.Panel.Commands;

public sealed record OptionCard(string Name, string About, OptionKind Kind, bool IsNeeded, string? Usual, IReadOnlyList<string> Choices);
