using HiveBot.Ids;
using HiveBot.Settings;

namespace HiveBot;

public sealed record Role(RoleId Id, string Name) : IPickable
{
    string IPickable.Id => Id.Text;
}
