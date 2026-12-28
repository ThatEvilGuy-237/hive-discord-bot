using HiveBot.Host.Panel.Fields;
using HiveBot.Ids;

namespace HiveBot.Host.Panel.Commands;

public sealed record ToolCard(
    string Name,
    string About,
    bool IsOn,
    bool ReadsOnly,
    bool AsksFirst,
    IReadOnlyList<AgentId> OnlyFor,
    IReadOnlyList<FieldView> Settings);
