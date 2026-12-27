using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using HiveBot.Host.Look;

namespace HiveBot.Host.Live;

public sealed class LiveUpdates
{
    private const int MostWaitingNews = 100;

    private static readonly TimeSpan SignOfLifeEvery = TimeSpan.FromSeconds(20);

    private readonly ConcurrentDictionary<Guid, Channel<LiveNews>> listeners = new ConcurrentDictionary<Guid, Channel<LiveNews>>();

    public LiveUpdates(IEnumerable<IChanges> sources, LookStore look)
    {
        foreach (IChanges source in sources)
        {
            source.Changed += () => Tell(LiveNews.Home);
        }

        look.Changed += () => Tell(LiveNews.Look);
    }

    public void Tell(LiveNews news)
    {
        foreach (Channel<LiveNews> listener in listeners.Values)
        {
            listener.Writer.TryWrite(news);
        }
    }

    public async IAsyncEnumerable<LiveNews> ListenAsync([EnumeratorCancellation] CancellationToken stop)
    {
        Guid id = Guid.NewGuid();
        Channel<LiveNews> channel = OpenChannel();
        listeners[id] = channel;
        try
        {
            yield return LiveNews.StillHere;
            while (!stop.IsCancellationRequested)
            {
                yield return await ReadNextAsync(channel.Reader, stop);
            }
        }
        finally
        {
            listeners.TryRemove(id, out _);
        }
    }

    private static Channel<LiveNews> OpenChannel()
    {
        BoundedChannelOptions options = new BoundedChannelOptions(MostWaitingNews);
        options.FullMode = BoundedChannelFullMode.DropOldest;
        return Channel.CreateBounded<LiveNews>(options);
    }

    private static async Task<LiveNews> ReadNextAsync(ChannelReader<LiveNews> reader, CancellationToken stop)
    {
        using CancellationTokenSource silence = CancellationTokenSource.CreateLinkedTokenSource(stop);
        silence.CancelAfter(SignOfLifeEvery);
        try
        {
            LiveNews next = await reader.ReadAsync(silence.Token);
            SkipTheSame(reader, next);
            return next;
        }
        catch (OperationCanceledException)
        {
            return LiveNews.StillHere;
        }
    }

    private static void SkipTheSame(ChannelReader<LiveNews> reader, LiveNews told)
    {
        while (reader.TryPeek(out LiveNews following) && following == told)
        {
            reader.TryRead(out _);
        }
    }
}
