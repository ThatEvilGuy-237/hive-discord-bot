using HiveBot.Ids;
using HiveBot.Settings;

namespace HiveBot;

public sealed record Agent(AgentId Id, string Name) : IPickable
{
    string IPickable.Id => Id.Text;
}
