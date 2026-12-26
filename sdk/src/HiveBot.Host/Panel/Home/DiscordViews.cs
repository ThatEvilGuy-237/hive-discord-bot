using HiveBot.DiscordNet.Lines;
using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Connections;

namespace HiveBot.Host.Panel.Home;

public sealed class DiscordViews(DiscordConnection connection, DiscordLine line, ServerMap servers)
{
    public DiscordView Read()
    {
        BotCard? bot = connection.Bot;
        DiscordState state = line.State;
        return new DiscordView(state.Status, state.Problem, bot?.Name, bot?.PictureUrl, bot?.InviteLink, bot?.SettingsLink, servers.Read().Count);
    }
}
