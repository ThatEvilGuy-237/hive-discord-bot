using HiveBot.Settings;

namespace HiveBot.Host.Panel.Commands;

public sealed record PickCard(string Id, string Name)
{
    public static PickCard Of(IPickable pick)
    {
        return new PickCard(pick.Id, pick.Name);
    }
}
