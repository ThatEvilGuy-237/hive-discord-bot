using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using PretendDiscord.Payloads;

namespace PretendDiscord.Api;

public abstract class PretendController(Town town) : ControllerBase
{
    private const int MissingRights = 50013;

    protected Town Town { get; } = town;

    protected bool IsTheBot => Request.Headers.Authorization == $"Bot {Town.Token}";

    protected string LiveAddress => $"ws://{Request.Host}/live";

    protected IActionResult NotKnown()
    {
        return StatusCode(StatusCodes.Status401Unauthorized, new ProblemPayload("401: Unauthorized", 0));
    }

    protected IActionResult NotAllowed()
    {
        return StatusCode(StatusCodes.Status403Forbidden, new ProblemPayload("Missing Permissions", MissingRights));
    }

    protected async Task<TPayload> ReadAsync<TPayload>()
    {
        if (!Request.HasFormContentType)
        {
            return (await Request.ReadFromJsonAsync<TPayload>(Wording.Options))!;
        }

        IFormCollection form = await Request.ReadFormAsync();
        return JsonSerializer.Deserialize<TPayload>(form["payload_json"].ToString(), Wording.Options)!;
    }
}
