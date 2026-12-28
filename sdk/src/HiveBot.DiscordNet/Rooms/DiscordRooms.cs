using Discord;
using Discord.WebSocket;
using HiveBot.Hive;
using HiveBot.Speaking;

namespace HiveBot.DiscordNet.Rooms;

public sealed class DiscordRooms(AgentWebhooks webhooks, KnownAgents agents, MentionWriter mentions, BotWords words)
{
    private readonly QuestionButtons buttons = new QuestionButtons(words);

    public IRoom Of(IMessageChannel channel)
    {
        return new DiscordRoom(channel, webhooks, agents, mentions, buttons);
    }

    public async Task<IRoom?> FindAsync(Place place, DiscordSocketClient? client)
    {
        bool isKnown = ulong.TryParse(place.Id.Text, out ulong id);
        if (!isKnown || client is null)
        {
            return null;
        }

        IChannel? channel = await client.GetChannelAsync(id);
        return channel is IMessageChannel room ? Of(room) : null;
    }
}
