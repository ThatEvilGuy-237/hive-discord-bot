using Microsoft.AspNetCore.Mvc;
using PretendDiscord.World;

namespace PretendDiscord.Api;

[ApiController]
[Route("pretend")]
public sealed class PeopleController(Town town) : ControllerBase
{
    private const string Alone = "private";

    [HttpPost("say")]
    public async Task<string> Say(string who, string room, string text, bool toTheBot)
    {
        Post post = await town.SayAsync(PersonCalled(who), PlaceCalled(room), toTheBot ? $"<@{town.Bot.Id}> {text}" : text);
        return post.Id;
    }

    [HttpPost("press")]
    public async Task<IActionResult> Press(string who, string room, string button)
    {
        Post asked = town.Posts.Last((Post post) => post.Buttons.Any((Button each) => each.Label == button));
        await town.PressAsync(PersonCalled(who), PlaceCalled(room), asked, button);
        return NoContent();
    }

    [HttpGet("posts")]
    public IReadOnlyList<PostCard> Posts()
    {
        return [.. town.Posts.Select((Post post) => new PostCard(post.Room, post.Author, post.Content, post.AnswerTo, [.. post.Buttons.Select((Button button) => button.Label)]))];
    }

    private Member PersonCalled(string name)
    {
        return town.Servers[0].Members.First((Member member) => member.Name == name);
    }

    private Room PlaceCalled(string name)
    {
        return name == Alone ? new Room("6000000000000000001", string.Empty, Room.Private) : town.Servers[0].Rooms.First((Room room) => room.Name == name);
    }
}
