using Microsoft.AspNetCore.Mvc;
using PretendDiscord.Payloads;
using PretendDiscord.World;

namespace PretendDiscord.Api;

[ApiController]
[Route("api/v10")]
public sealed class HooksController(Town town) : PretendController(town)
{
    private const int UnknownHook = 10015;
    private const int WithWords = 4;
    private const int OnlyForYou = 64;

    [HttpGet("webhooks/{id}/{token}")]
    public HookPayload Show(string id, string token)
    {
        return Town.FindHook(id)!.Describe(Town);
    }

    [HttpPatch("webhooks/{id}")]
    public HookPayload Change(string id, HookWish wish)
    {
        Hook hook = Town.FindHook(id)!;
        hook.HasPicture = wish.Avatar is not null;
        return hook.Describe(Town);
    }

    [HttpPost("webhooks/{id}/{token}")]
    public async Task<IActionResult> Say(string id, string token, [FromQuery(Name = "thread_id")] string? thread)
    {
        SaidPayload said = await ReadAsync<SaidPayload>();
        if (id == Town.Bot.Id)
        {
            return Ok(Answer(said.Content, said.Flags, Town.RoomOfCall(token)));
        }

        if (Town.FindHook(id) is not Hook hook)
        {
            return NotFound(new ProblemPayload("Unknown Webhook", UnknownHook));
        }

        Post post = new Post(Ids.Next(), thread ?? hook.Room, hook.Id, string.Empty);
        post.Take(said);
        Town.Add(post);
        return Ok(Town.Describe(post, Town.Bot, Town.FindRoom(post.Room)));
    }

    [HttpPatch("webhooks/{id}/{token}/messages/@original")]
    public async Task<MessagePayload> ChangeAnswer(string id, string token)
    {
        SaidPayload said = await ReadAsync<SaidPayload>();
        return Answer(said.Content, said.Flags, Town.RoomOfCall(token));
    }

    [HttpPost("interactions/{id}/{token}/callback")]
    public async Task<IActionResult> TakeCall(string id, string token)
    {
        CallAnswerPayload answer = await ReadAsync<CallAnswerPayload>();
        Town.CallAnswers.Enqueue(answer);
        if (answer.Type == WithWords)
        {
            Answer(answer.Data?.Content, answer.Data?.Flags, Town.RoomOfCall(token));
        }

        return NoContent();
    }

    private MessagePayload Answer(string? words, int? flags, Room room)
    {
        Post post = Town.Add(new Post(Ids.Next(), room.Id, Town.Bot.Id, words ?? string.Empty));
        post.IsHidden = flags == OnlyForYou;
        return Town.Describe(post, Town.Bot, room);
    }
}
