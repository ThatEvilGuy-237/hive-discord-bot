using HiveBot.DiscordNet.Connection;
using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Connections;

namespace HiveBot.Host.Panel.Home;

public sealed class DiscordViewMaker(DiscordConnection connection, DiscordGateway gateway, ServerMap servers)
{
    public DiscordView Read()
    {
        BotCard? bot = connection.Bot;
        DiscordState state = gateway.State;
        return new DiscordView(state.Status, state.Problem, bot?.Name, bot?.PictureUrl, bot?.InviteLink, bot?.SettingsLink, servers.Read().Count);
    }
}
