using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using HiveBot.Host.Live;
using HiveBot.Texts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Live;

[ApiController]
[Route("api/live")]
public sealed class LiveController(LiveUpdates live) : ControllerBase
{
    private const string EventName = "news";

    [HttpGet]
    public IResult Listen(CancellationToken stop)
    {
        return TypedResults.ServerSentEvents(ReadAsync(stop));
    }

    private async IAsyncEnumerable<SseItem<string>> ReadAsync([EnumeratorCancellation] CancellationToken stop)
    {
        await foreach (LiveNews news in live.ListenAsync(stop))
        {
            yield return new SseItem<string>(news.ToWord(), EventName);
        }
    }
}
