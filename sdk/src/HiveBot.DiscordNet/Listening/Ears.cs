using Discord.WebSocket;
using HiveBot.Channels;
using HiveBot.DiscordNet.Lines;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Listening;
using Microsoft.Extensions.Logging;

namespace HiveBot.DiscordNet.Listening;

public sealed class Ears(MessageReader reader, ChannelBook channels, Listener listener, DiscordRooms rooms, ILogger<Ears> log) : IOnDiscord
{
    public void Attach(DiscordSocketClient client)
    {
        client.MessageReceived += (SocketMessage message) =>
        {
            Hear(message, client);
            return Task.CompletedTask;
        };
    }

    public Task BeginAsync(DiscordSocketClient client)
    {
        return Task.CompletedTask;
    }

    private void Hear(SocketMessage message, DiscordSocketClient client)
    {
        try
        {
            if (reader.Read(message, client) is HeardMessage heard && channels.Find(heard.Place) is ChannelSettings settings)
            {
                listener.Hear(heard, settings, rooms.Of(message.Channel));
            }
        }
        catch (Exception problem)
        {
            log.LogError(problem, "A message could not be read.");
        }
    }
}
