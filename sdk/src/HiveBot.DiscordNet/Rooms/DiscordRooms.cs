using Discord;
using Discord.WebSocket;
using HiveBot.DiscordNet.Lines;
using HiveBot.Hive;
using HiveBot.Speaking;

namespace HiveBot.DiscordNet.Rooms;

public sealed class DiscordRooms(OwnFaces faces, KnownAgents agents, BotWords words)
{
    public IRoom Of(IMessageChannel channel)
    {
        return new DiscordRoom(channel, faces, agents, words);
    }

    public async Task<IRoom?> FindAsync(Place place, DiscordSocketClient? client)
    {
        bool isKnown = ulong.TryParse(place.Id, out ulong id);
        return isKnown && client is not null && await client.GetChannelAsync(id) is IMessageChannel channel ? Of(channel) : null;
    }
}
