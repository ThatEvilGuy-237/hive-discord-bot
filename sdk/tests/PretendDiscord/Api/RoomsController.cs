using Microsoft.AspNetCore.Mvc;
using PretendDiscord.Payloads;
using PretendDiscord.World;

namespace PretendDiscord.Api;

[ApiController]
[Route("api/v10/channels/{room}")]
public sealed class RoomsController(Town town) : PretendController(town)
{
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
            return NotAllowed();
        }

        Post post = Town.Add(new Post(Ids.Next(), room, Town.Bot.Id, string.Empty));
        post.Take(await ReadAsync<SaidPayload>());
        return Ok(Town.Describe(post, Town.Bot, Town.FindRoom(room)));
    }

    [HttpPatch("messages/{id}")]
    public async Task<MessagePayload> Change(string room, string id)
    {
        Post post = Town.Find(id)!;
        post.Take(await ReadAsync<SaidPayload>());
        return Town.Describe(post, Town.Bot, Town.FindRoom(room));
    }

    [HttpGet("webhooks")]
    public IActionResult Hooks(string room)
    {
        return Town.AllowsHooks ? Ok(Town.Hooks.Where((Hook hook) => hook.Room == room).Select((Hook hook) => hook.Describe(Town))) : NotAllowed();
    }

    [HttpPost("webhooks")]
    public IActionResult AddHook(string room, HookWish wish)
    {
        return Town.AllowsHooks ? Ok(Town.AddHook(room, wish.Name!, wish.Avatar is not null).Describe(Town)) : NotAllowed();
    }
}
