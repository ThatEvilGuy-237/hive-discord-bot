using HiveBot.Channels;
using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Connections;
using HiveBot.Host.Panel.Choices;
using HiveBot.Ids;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Channels;

[ApiController]
[Route("api/channels")]
public sealed class ChannelsController(
    ChannelStore channels,
    ChannelViewMaker views,
    ServerMap servers,
    AvailableChoicesReader available,
    DiscordConnection discord) : ControllerBase
{
    private const string PrivateName = "Private messages";

    [HttpGet]
    public async Task<ChannelsView> List(CancellationToken stop)
    {
        AvailableChoices choices = await available.ReadAsync(stop);
        return new ChannelsView(views.Read(), choices.Servers, choices.Agents, discord.Bot?.InviteLink);
    }

    [HttpPut("{id}")]
    public async Task<ChannelView> Save(string id, ChannelBody body, CancellationToken stop)
    {
        if (string.IsNullOrWhiteSpace(body.Agent))
        {
            throw new PanelRefusedException("Choose an agent for this channel.");
        }

        AgentId agent = new AgentId(body.Agent);
        ChannelSettings before = FindOrBegin(new PlaceId(id), agent);
        ChannelSettings settings = before with { Agent = agent, Way = body.Way, ListensAlong = body.ListensAlong, IsOn = body.IsOn };
        await channels.SaveAsync(settings, stop);
        return views.Describe(settings);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remove(string id, CancellationToken stop)
    {
        await channels.RemoveAsync(new PlaceId(id), stop);
        return NoContent();
    }

    private ChannelSettings FindOrBegin(PlaceId id, AgentId agent)
    {
        if (id == PlaceId.PrivateTalks)
        {
            return ChannelSettings.Begin(id, PrivateName, agent);
        }

        FoundChannel? found = servers.FindChannel(id);
        if (found is not null)
        {
            return ChannelSettings.Begin(id, found.Channel.Name, agent) with { Server = found.Server.Id, ServerName = found.Server.Name };
        }

        return channels.Find(id) ?? throw new PanelRefusedException("The bot does not see this channel. Is it on that server?");
    }
}
