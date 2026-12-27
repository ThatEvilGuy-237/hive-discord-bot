using System.Net.Mime;
using Hive.Contracts.Agents;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Hive;
using HiveBot.Host.Connections;
using HiveBot.Host.Web;
using HiveBot.Ids;
using HiveBot.Storage;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Agents;

[ApiController]
[Route("api/agents")]
public sealed class AgentsController(
    IHive hive,
    AgentCardMaker cards,
    HiveConnection connection,
    PictureStore chosenPictures,
    IAgentPictures pictures) : ControllerBase
{
    private const byte JpegBegins = 0xFF;

    [HttpGet]
    public async Task<AgentsView> List(CancellationToken stop)
    {
        await connection.TryReadingAgentsAsync(stop);
        return new AgentsView(cards.Read(), connection.State.Host);
    }

    [HttpPost]
    public async Task<AgentCard> Add(NewAgentBody body, CancellationToken stop)
    {
        AgentView made = await hive.AddAgentAsync(body.ToRequest(), stop);
        await connection.TryReadingAgentsAsync(stop);
        return cards.Describe(made);
    }

    [HttpGet("{name}/picture")]
    public async Task<IActionResult> Picture(string name, CancellationToken stop)
    {
        byte[]? picture = await pictures.ReadAsync(new AgentId(name), stop);
        return picture is null ? NotFound() : File(picture, KindOf(picture));
    }

    [HttpPut("{name}/picture")]
    [RequestSizeLimit(PictureStore.BiggestPicture)]
    public async Task<IActionResult> ChangePicture(string name, CancellationToken stop)
    {
        byte[] picture = await Request.ReadBytesAsync(stop);
        await chosenPictures.SaveAsync(name, picture, stop);
        return NoContent();
    }

    [HttpDelete("{name}/picture")]
    public IActionResult RemovePicture(string name)
    {
        chosenPictures.Remove(name);
        return NoContent();
    }

    private static string KindOf(byte[] picture)
    {
        return picture[0] == JpegBegins ? MediaTypeNames.Image.Jpeg : MediaTypeNames.Image.Png;
    }
}
