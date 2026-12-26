using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;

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
    public IActionResult Change(JsonObject change)
    {
        Town.Calls.Enqueue(change);
        JsonObject user = Town.Bot.User;
        user["username"] = change["username"]?.DeepClone() ?? user["username"]!.DeepClone();
        return Ok(user);
    }

    [HttpGet("oauth2/applications/@me")]
    [HttpGet("applications/@me")]
    public IActionResult Application()
    {
        JsonObject application = new JsonObject
        {
            ["id"] = Town.Bot.Id,
            ["name"] = Town.Bot.Name,
            ["icon"] = null,
            ["description"] = string.Empty,
            ["bot_public"] = true,
            ["bot_require_code_grant"] = false,
            ["verify_key"] = "none",
            ["flags"] = Town.Flags,
            ["owner"] = Town.Bot.User,
        };
        return IsTheBot ? Ok(application) : NotKnown();
    }

    [HttpGet("gateway")]
    [HttpGet("gateway/bot")]
    public IActionResult Gateway()
    {
        JsonObject limits = new JsonObject { ["total"] = 1000, ["remaining"] = 999, ["reset_after"] = 0, ["max_concurrency"] = 1 };
        return Ok(new JsonObject { ["url"] = LiveAddress, ["shards"] = 1, ["session_start_limit"] = limits });
    }

    [HttpPut("applications/{id}/commands")]
    public IActionResult Commands(string id, JsonArray commands)
    {
        Town.Commands = commands;
        Town.CommandsSent += 1;
        JsonArray made = [.. commands.Select((JsonNode? one) => Made(one!.AsObject(), id))];
        return Ok(made);
    }

    [Route("/live")]
    public async Task Live()
    {
        using System.Net.WebSockets.WebSocket socket = await HttpContext.WebSockets.AcceptWebSocketAsync();
        await Town.Wire.ServeAsync(socket, Town, LiveAddress, HttpContext.RequestAborted);
    }

    private static JsonNode Made(JsonObject command, string application)
    {
        JsonObject made = command.DeepClone().AsObject();
        made["id"] = Ids.Next();
        made["application_id"] = application;
        made["version"] = Ids.Next();
        made["type"] = 1;
        return made;
    }
}
