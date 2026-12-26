using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;
using PretendDiscord.World;

namespace PretendDiscord.Api;

[ApiController]
[Route("api/v10")]
public sealed class HooksController(Town town) : PretendController(town)
{
    public static JsonObject Describe(Hook hook, Town town)
    {
        return new JsonObject
        {
            ["id"] = hook.Id,
            ["type"] = 1,
            ["guild_id"] = town.FindServerOf(hook.Room).Id,
            ["channel_id"] = hook.Room,
            ["name"] = hook.Name,
            ["avatar"] = null,
            ["token"] = hook.Token,
            ["application_id"] = town.Bot.Id,
            ["user"] = town.Bot.User,
        };
    }

    [HttpGet("webhooks/{id}/{token}")]
    public IActionResult Show(string id, string token)
    {
        return Ok(Describe(Town.FindHook(id)!, Town));
    }

    [HttpPatch("webhooks/{id}")]
    public IActionResult Change(string id, JsonObject change)
    {
        Hook hook = Town.FindHook(id)!;
        hook.HasPicture = change["avatar"] is not null;
        return Ok(Describe(hook, Town));
    }

    [HttpPost("webhooks/{id}/{token}")]
    public async Task<IActionResult> Say(string id, string token, [FromQuery(Name = "thread_id")] string? thread)
    {
        JsonObject said = await ReadAsync(Request);
        if (id == Town.Bot.Id)
        {
            return Ok(Answer(said, Town.RoomOfCall(token)!));
        }

        if (Town.FindHook(id) is not Hook hook)
        {
            return NotFound(new JsonObject { ["message"] = "Unknown Webhook", ["code"] = 10015 });
        }

        Post post = Town.Add(new Post(Ids.Next(), thread ?? hook.Room, hook.Id, (string?)said["content"] ?? string.Empty));
        return Ok(Town.Describe(post, Town.Bot, Town.FindServerOf(hook.Room).Rooms.First((Room one) => one.Id == post.Room), []));
    }

    [HttpPatch("webhooks/{id}/{token}/messages/@original")]
    public async Task<IActionResult> ChangeAnswer(string id, string token)
    {
        return Ok(Answer(await ReadAsync(Request), Town.RoomOfCall(token)!));
    }

    [HttpPost("interactions/{id}/{token}/callback")]
    public async Task<IActionResult> TakeCall(string id, string token)
    {
        JsonObject answer = await ReadAsync(Request);
        Town.Calls.Enqueue(answer);
        if ((int)answer["type"]! == 4)
        {
            Answer(answer["data"]!.AsObject(), Town.RoomOfCall(token)!);
        }

        return NoContent();
    }

    private JsonObject Answer(JsonObject said, Room room)
    {
        const int OnlyForYou = 64;
        Post post = new Post(Ids.Next(), room.Id, Town.Bot.Id, (string?)said["content"] ?? string.Empty);
        post.IsHidden = ((int?)said["flags"] ?? 0) == OnlyForYou;
        Town.Add(post);
        return Town.Describe(post, Town.Bot, room, []);
    }
}
