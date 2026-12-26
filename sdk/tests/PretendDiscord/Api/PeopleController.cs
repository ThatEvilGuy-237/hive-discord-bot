using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;
using PretendDiscord.World;

namespace PretendDiscord.Api;

[ApiController]
[Route("pretend")]
public sealed class PeopleController(Town town) : ControllerBase
{
    [HttpPost("say")]
    public async Task<IActionResult> Say(string who, string room, string text, bool toTheBot)
    {
        Room place = PlaceCalled(room);
        Post post = await town.SayAsync(PersonCalled(who), place, toTheBot ? $"<@{town.Bot.Id}> {text}" : text);
        return Ok(post.Id);
    }

    [HttpPost("press")]
    public async Task<IActionResult> Press(string who, string room, string button)
    {
        Post asked = town.Posts.Last((Post one) => one.Buttons.Any(((string Label, string Name) each) => each.Label == button));
        await town.PressAsync(PersonCalled(who), PlaceCalled(room), asked, button);
        return NoContent();
    }

    [HttpGet("posts")]
    public JsonArray Posts()
    {
        return [.. town.Posts.Select((Post post) => (JsonNode)new JsonObject { ["room"] = post.Room, ["author"] = post.Author, ["content"] = post.Content, ["answerTo"] = post.AnswerTo, ["buttons"] = new JsonArray([.. post.Buttons.Select(((string Label, string Name) one) => JsonValue.Create(one.Label))]) })];
    }

    private Member PersonCalled(string name)
    {
        return town.Servers[0].Members.First((Member one) => one.Name == name);
    }

    private Room PlaceCalled(string name)
    {
        return name == "private" ? new Room("6000000000000000001", string.Empty, Room.Private) : town.Servers[0].Rooms.First((Room one) => one.Name == name);
    }
}
