using HiveBot.Host.Panel.Fields;

namespace HiveBot.Host.Panel.Commands;

public sealed record ToolCard(
    string Name,
    string About,
    bool IsOn,
    bool ReadsOnly,
    IReadOnlyList<string> OnlyFor,
    IReadOnlyList<FieldView> Settings);
