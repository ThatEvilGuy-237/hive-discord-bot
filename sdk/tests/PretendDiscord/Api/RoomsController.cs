using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;
using PretendDiscord.World;

namespace PretendDiscord.Api;

[ApiController]
[Route("api/v10/channels/{room}")]
public sealed class RoomsController(Town town) : PretendController(town)
{
    private const int MissingRights = 50013;

    [HttpPost("typing")]
    public IActionResult Typing(string room)
    {
        Town.Typed += 1;
        return NoContent();
    }

    [HttpPost("messages")]
    public async Task<IActionResult> Say(string room)
    {
        if (Town.RefusesPosts == room)
        {
            return NotAllowed("Missing Permissions", MissingRights);
        }

        JsonObject said = await ReadAsync(Request);
        Post post = new Post(Ids.Next(), room, Town.Bot.Id, (string?)said["content"] ?? string.Empty);
        post.AnswerTo = (string?)said["message_reference"]?["message_id"];
        post.Components = said["components"]?.DeepClone().AsArray() ?? [];
        post.Mentions = said["allowed_mentions"]?.DeepClone();
        Town.Add(post);
        return Ok(Town.Describe(post, Town.Bot, RoomOf(room), []));
    }

    [HttpPatch("messages/{id}")]
    public async Task<IActionResult> Change(string room, string id)
    {
        JsonObject change = await ReadAsync(Request);
        Post post = Town.Find(id)!;
        post.Content = (string?)change["content"] ?? post.Content;
        post.Components = change["components"]?.DeepClone().AsArray() ?? post.Components;
        return Ok(Town.Describe(post, Town.Bot, RoomOf(room), []));
    }

    [HttpGet("webhooks")]
    public IActionResult Hooks(string room)
    {
        return Town.AllowsHooks
            ? Ok(new JsonArray([.. Town.Hooks.Where((Hook one) => one.Room == room).Select((Hook one) => (JsonNode)HooksController.Describe(one, Town))]))
            : NotAllowed("Missing Permissions", MissingRights);
    }

    [HttpPost("webhooks")]
    public IActionResult AddHook(string room, JsonObject wish)
    {
        return Town.AllowsHooks
            ? Ok(HooksController.Describe(Town.AddHook(room, (string)wish["name"]!, wish["avatar"] is not null), Town))
            : NotAllowed("Missing Permissions", MissingRights);
    }

    private Room RoomOf(string id)
    {
        return Town.Servers.SelectMany((Server server) => server.Rooms).FirstOrDefault((Room one) => one.Id == id) ?? new Room(id, string.Empty, Room.Private);
    }
}
