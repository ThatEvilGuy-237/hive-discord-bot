using Hive.Contracts.Agents;
using HiveBot.DiscordNet.Servers;
using HiveBot.Hive;
using HiveBot.Ids;
using HiveBot.Settings;

namespace HiveBot.Host.Connections;

public sealed class PickFinder(ServerMap servers, KnownAgents agents) : IPickFinder
{
    public IPickable? Find(SettingKind kind, string id)
    {
        return kind switch
        {
            SettingKind.Channel => FindPlace(new PlaceId(id)),
            SettingKind.Role => FindRole(new RoleId(id)),
            SettingKind.Agent => FindAgent(new AgentId(id)),
            _ => null,
        };
    }

    public Place? FindPlace(PlaceId id)
    {
        FoundChannel? found = servers.FindChannel(id);
        return found is null ? null : new Place(id, found.Channel.Name, PlaceKind.Channel) with { Server = found.Server.Id };
    }

    public Role? FindRole(RoleId id)
    {
        RoleCard? role = servers.FindRole(id);
        return role is null ? null : new Role(role.Id, role.Name);
    }

    private Agent? FindAgent(AgentId id)
    {
        AgentView? agent = agents.Find(id);
        return agent is null ? null : new Agent(id, agent.DisplayName);
    }
}
