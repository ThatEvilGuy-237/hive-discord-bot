using Hive.Contracts.Agents;
using HiveBot.DiscordNet.Servers;
using HiveBot.Hive;
using HiveBot.Settings;

namespace HiveBot.Host.Connections;

public sealed class Picks(ServerMap servers, KnownAgents agents) : IPicks
{
    public IPick? Find(SettingKind kind, string id)
    {
        return kind switch
        {
            SettingKind.Channel => FindPlace(id),
            SettingKind.Role => FindRole(id),
            SettingKind.Agent => FindAgent(id),
            _ => null,
        };
    }

    public Place? FindPlace(string id)
    {
        foreach (ServerCard server in servers.Read())
        {
            if (server.Channels.FirstOrDefault((ChannelCard one) => one.Id == id) is ChannelCard channel)
            {
                return new Place(channel.Id, channel.Name, PlaceKind.Channel) with { Server = server.Id };
            }
        }

        return null;
    }

    public Role? FindRole(string id)
    {
        RoleCard? role = servers.Read().SelectMany((ServerCard server) => server.Roles).FirstOrDefault((RoleCard one) => one.Id == id);
        return role is null ? null : new Role(role.Id, role.Name);
    }

    private Agent? FindAgent(string id)
    {
        return agents.Find(id) is AgentView agent ? new Agent(agent.Name, agent.DisplayName) : null;
    }
}
