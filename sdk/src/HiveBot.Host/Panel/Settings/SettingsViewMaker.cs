using HiveBot.DiscordNet.Connection;
using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Connections;
using HiveBot.Host.Settings;

namespace HiveBot.Host.Panel.Settings;

public sealed class SettingsViewMaker(
    BotSettingsStore settings,
    HiveConnection hive,
    DiscordConnection discord,
    DiscordGateway gateway,
    ServerMap servers)
{
    public async Task<SettingsView> ReadAsync(CancellationToken stop)
    {
        BotCard? bot = await discord.ReadBotAsync(stop);
        BotSettings now = settings.Now;
        bool hasToken = now.DiscordToken is not null;
        return new SettingsView(
            hasToken,
            bot,
            gateway.State,
            hive.State,
            ReadHiveAddress(now),
            now.OwnFaces,
            now.AsksFirst,
            now.Answers,
            ReadRoles());
    }

    private static string? ReadHiveAddress(BotSettings now)
    {
        return now.HiveAddress is null ? null : new Uri(now.HiveAddress).GetLeftPart(UriPartial.Authority);
    }

    private IReadOnlyList<RoleChoice> ReadRoles()
    {
        List<RoleChoice> choices = [];
        foreach (ServerCard server in servers.Read())
        {
            choices.AddRange(server.Roles.Select((RoleCard role) => new RoleChoice(role.Id, role.Name, server.Name)));
        }

        return choices;
    }
}
