using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using HiveBot.Host.Live;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Live;

[ApiController]
[Route("api/live")]
public sealed class LiveController(LiveLine live) : ControllerBase
{
    [HttpGet]
    public IResult Listen(CancellationToken stop)
    {
        return TypedResults.ServerSentEvents(ReadAsync(stop));
    }

    private async IAsyncEnumerable<SseItem<string>> ReadAsync([EnumeratorCancellation] CancellationToken stop)
    {
        await foreach (string what in live.ListenAsync(stop))
        {
            yield return new SseItem<string>(what, "news");
        }
    }
}
