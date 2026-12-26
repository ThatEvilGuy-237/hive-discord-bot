using System.Net.Mime;
using Hive.Contracts.Agents;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Hive;
using HiveBot.Host.Connections;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Agents;

[ApiController]
[Route("api/agents")]
public sealed class AgentsController(IHive hive, AgentCards cards, BotConnections connections, PictureBook own, IAgentPictures pictures) : ControllerBase
{
    private const int BiggestPicture = 2_000_000;
    private const byte JpegBegins = 0xFF;

    [HttpGet]
    public async Task<AgentsView> List(CancellationToken stop)
    {
        await connections.TryReadingAgentsAsync(stop);
        return new AgentsView(cards.Read(), connections.Hive.Host);
    }

    [HttpPost]
    public async Task<AgentCard> Add(NewAgentBody body, CancellationToken stop)
    {
        NewAgentRequest wish = new NewAgentRequest();
        wish.DisplayName = body.DisplayName;
        wish.Instructions = body.Instructions;
        wish.Remembers = body.Remembers?.ToWord();
        wish.KnowsPeople = body.KnowsPeople;
        wish.Careful = body.Careful;
        wish.Face = body.Face;
        AgentView made = await hive.AddAgentAsync(wish, stop);
        await connections.TryReadingAgentsAsync(stop);
        return cards.Describe(made);
    }

    [HttpGet("{name}/picture")]
    public async Task<IActionResult> Picture(string name, CancellationToken stop)
    {
        byte[]? picture = await pictures.ReadAsync(name, stop);
        return picture is null ? NotFound() : File(picture, picture[0] == JpegBegins ? MediaTypeNames.Image.Jpeg : MediaTypeNames.Image.Png);
    }

    [HttpPut("{name}/picture")]
    [RequestSizeLimit(BiggestPicture)]
    public async Task<IActionResult> ChangePicture(string name, CancellationToken stop)
    {
        using MemoryStream picture = new MemoryStream();
        await Request.Body.CopyToAsync(picture, stop);
        await own.SaveAsync(name, picture.ToArray(), stop);
        return NoContent();
    }

    [HttpDelete("{name}/picture")]
    public IActionResult RemovePicture(string name)
    {
        own.Remove(name);
        return NoContent();
    }
}
