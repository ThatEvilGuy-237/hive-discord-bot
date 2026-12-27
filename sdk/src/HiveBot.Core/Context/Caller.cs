using HiveBot.Ids;

namespace HiveBot.Context;

public sealed record Caller(Person Person, bool LooksAfterTheServer, IReadOnlyList<RoleId> Roles)
{
    public bool Has(Role? role)
    {
        return role is not null && Roles.Contains(role.Id);
    }
}
