using HiveBot.Channels;
using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Connections;
using HiveBot.Host.Panel.Agents;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Channels;

[ApiController]
[Route("api/channels")]
public sealed class ChannelsController(ChannelBook channels, ServerMap servers, AgentCards cards, BotConnections connections) : ControllerBase
{
    private const string PrivateName = "Private messages";

    [HttpGet]
    public async Task<ChannelsView> List(CancellationToken stop)
    {
        await connections.TryReadingAgentsAsync(stop);
        return new ChannelsView([.. channels.All.Select(ChannelView.Of)], servers.Read(), cards.Read(), connections.Bot?.InviteLink);
    }

    [HttpPut("{id}")]
    public async Task<ChannelView> Save(string id, ChannelBody body, CancellationToken stop)
    {
        if (string.IsNullOrWhiteSpace(body.Agent))
        {
            throw new PanelRefusedException("Choose an agent for this channel.");
        }

        ChannelSettings settings = Name(id) with { Agent = body.Agent, Way = body.Way, ListensAlong = body.ListensAlong, IsOn = body.IsOn };
        await channels.SaveAsync(settings, stop);
        return ChannelView.Of(settings);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remove(string id, CancellationToken stop)
    {
        await channels.RemoveAsync(id, stop);
        return NoContent();
    }

    private ChannelSettings Name(string id)
    {
        if (id == ChannelSettings.PrivateTalks)
        {
            return new ChannelSettings(id, PrivateName, string.Empty, SpeakWay.WhenAsked);
        }

        foreach (ServerCard server in servers.Read())
        {
            if (server.Channels.FirstOrDefault((ChannelCard one) => one.Id == id) is ChannelCard channel)
            {
                return new ChannelSettings(id, channel.Name, string.Empty, SpeakWay.WhenAsked) with { Server = server.Id, ServerName = server.Name };
            }
        }

        return channels.Find(id) ?? throw new PanelRefusedException("The bot does not see this channel. Is it on that server?");
    }
}
