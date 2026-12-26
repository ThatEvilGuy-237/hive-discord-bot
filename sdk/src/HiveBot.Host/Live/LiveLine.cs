using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Channels;

namespace HiveBot.Host.Live;

public sealed class LiveLine
{
    public const string Home = "home";
    public const string Practice = "practice";
    public const string Look = "look";
    public const string Still = "still";

    private const int NewsAtMost = 100;

    private static readonly TimeSpan Breath = TimeSpan.FromSeconds(20);

    private readonly ConcurrentDictionary<Guid, Channel<string>> listeners = new ConcurrentDictionary<Guid, Channel<string>>();

    public void Tell(string what)
    {
        foreach (Channel<string> one in listeners.Values)
        {
            one.Writer.TryWrite(what);
        }
    }

    public async IAsyncEnumerable<string> ListenAsync([EnumeratorCancellation] CancellationToken stop)
    {
        Guid me = Guid.NewGuid();
        BoundedChannelOptions options = new BoundedChannelOptions(NewsAtMost);
        options.FullMode = BoundedChannelFullMode.DropOldest;
        Channel<string> news = Channel.CreateBounded<string>(options);
        listeners[me] = news;
        try
        {
            yield return Still;
            while (!stop.IsCancellationRequested)
            {
                yield return await NextAsync(news.Reader, stop);
            }
        }
        finally
        {
            listeners.TryRemove(me, out _);
        }
    }

    private static async Task<string> NextAsync(ChannelReader<string> news, CancellationToken stop)
    {
        using CancellationTokenSource breath = CancellationTokenSource.CreateLinkedTokenSource(stop);
        breath.CancelAfter(Breath);
        try
        {
            string next = await news.ReadAsync(breath.Token);
            while (news.TryPeek(out string? same) && same == next)
            {
                news.TryRead(out _);
            }

            return next;
        }
        catch (OperationCanceledException)
        {
            return Still;
        }
    }
}
