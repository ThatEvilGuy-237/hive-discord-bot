using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;

namespace PretendDiscord.Api;

public abstract class PretendController(Town town) : ControllerBase
{
    protected Town Town { get; } = town;

    protected bool IsTheBot => Request.Headers.Authorization == $"Bot {Town.Token}";

    protected string LiveAddress => $"ws://{Request.Host}/live";

    protected IActionResult NotKnown()
    {
        return StatusCode(StatusCodes.Status401Unauthorized, new JsonObject { ["message"] = "401: Unauthorized", ["code"] = 0 });
    }

    protected IActionResult NotAllowed(string why, int code)
    {
        return StatusCode(StatusCodes.Status403Forbidden, new JsonObject { ["message"] = why, ["code"] = code });
    }

    protected static async Task<JsonObject> ReadAsync(HttpRequest request)
    {
        if (!request.HasFormContentType)
        {
            return (await request.ReadFromJsonAsync<JsonObject>())!;
        }

        IFormCollection form = await request.ReadFormAsync();
        return JsonNode.Parse(form["payload_json"].ToString())!.AsObject();
    }
}
