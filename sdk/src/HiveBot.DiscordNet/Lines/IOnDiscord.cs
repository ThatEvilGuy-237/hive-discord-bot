using Discord.WebSocket;

namespace HiveBot.DiscordNet.Lines;

public interface IOnDiscord
{
    void Attach(DiscordSocketClient client)
    {
    }

    Task BeginAsync(DiscordSocketClient client)
    {
        return Task.CompletedTask;
    }
}
