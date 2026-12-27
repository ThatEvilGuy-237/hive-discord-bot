using System.Net.WebSockets;
using Microsoft.AspNetCore.Mvc;
using PretendDiscord.Payloads;

namespace PretendDiscord.Api;

[ApiController]
[Route("api/v10")]
public sealed class BotController(Town town) : PretendController(town)
{
    [HttpGet("users/@me")]
    public IActionResult Me()
    {
        return IsTheBot ? Ok(Town.Bot.User) : NotKnown();
    }

    [HttpPatch("users/@me")]
    public UserPayload Change(NameWish wish)
    {
        Town.Names.Enqueue(wish.Username ?? string.Empty);
        return Town.Bot.User with { Username = wish.Username ?? Town.Bot.Name };
    }

    [HttpGet("oauth2/applications/@me")]
    [HttpGet("applications/@me")]
    public IActionResult Application()
    {
        return IsTheBot ? Ok(Town.Application) : NotKnown();
    }

    [HttpGet("gateway")]
    [HttpGet("gateway/bot")]
    public GatewayPayload Gateway()
    {
        return new GatewayPayload(LiveAddress, 1, new SessionLimitPayload(1000, 999, 0, 1));
    }

    [HttpPut("applications/{id}/commands")]
    public IReadOnlyList<CommandPayload> Commands(string id, IReadOnlyList<CommandPayload> commands)
    {
        Town.Commands = commands;
        Town.CommandsSent += 1;
        return [.. commands.Select((CommandPayload command) => command with { Id = Ids.Next(), ApplicationId = id, Version = Ids.Next(), Type = 1 })];
    }

    [Route("/live")]
    public async Task Live()
    {
        using WebSocket socket = await HttpContext.WebSockets.AcceptWebSocketAsync();
        await Town.Wire.ServeAsync(socket, Town, LiveAddress, HttpContext.RequestAborted);
    }
}
