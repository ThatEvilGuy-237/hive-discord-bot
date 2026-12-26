using Hive.Contracts.Agents;
using HiveBot.Commands;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Hive;
using HiveBot.Host.Connections;
using HiveBot.Tools;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Agents;

[ApiController]
[Route("api/agents")]
public sealed class AgentsController(IHive hive, AgentCards cards, BotConnections connections, FaceBook own, IAgentPictures pictures, ToolKit tools, CommandBook commands) : ControllerBase
{
    private const int BiggestPicture = 2_000_000;
    private const byte JpegBegins = 0xFF;

    [HttpGet]
    public async Task<AgentsView> List(CancellationToken stop)
    {
        await connections.TryReadingAgentsAsync(stop);
        IReadOnlyList<ToolView> own = [.. tools.All.Select((OwnTool one) => new ToolView(one.Name, one.About, one.ReadsOnly, one.Box.OnlyFor))];
        return new AgentsView(cards.Read(), own, [.. commands.All.Select((OwnCommand one) => new CommandView(one.Name, one.About))], connections.Hive.Host);
    }

    [HttpPost]
    public async Task<AgentCard> Add(NewAgentBody body, CancellationToken stop)
    {
        NewAgentRequest wish = new NewAgentRequest();
        wish.DisplayName = body.DisplayName;
        wish.Instructions = body.Instructions;
        wish.Remembers = body.Remembers;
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
        return picture is null ? NotFound() : File(picture, picture[0] == JpegBegins ? "image/jpeg" : "image/png");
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
