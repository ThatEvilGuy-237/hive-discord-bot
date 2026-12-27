using Discord.WebSocket;

namespace HiveBot.DiscordNet.Connection;

public interface IDiscordHandler
{
    void Attach(DiscordSocketClient client)
    {
    }

    Task BeginAsync(DiscordSocketClient client)
    {
        return Task.CompletedTask;
    }
}
