using System.Collections.Concurrent;
using HiveBot.Ids;
using HiveBot.Questions;

namespace HiveBot.Speaking;

public sealed class PlaceWorkers(WorkerServices services, BotTiming timing) : IAsyncDisposable
{
    private readonly ConcurrentDictionary<PlaceId, PlaceWorker> workers = new ConcurrentDictionary<PlaceId, PlaceWorker>();
    private readonly CancellationTokenSource closing = new CancellationTokenSource();
    private readonly BotTiming practice = BotTiming.ForPractice();

    public PlaceWorker Of(Place place)
    {
        PlaceWorker worker = workers.GetOrAdd(place.Id, (PlaceId _) => Make(place));
        worker.Open(closing.Token);
        return worker;
    }

    public void ResumeOpenQuestions()
    {
        foreach (OpenQuestion question in services.Questions.All)
        {
            Of(question.Place).ResumeQuestion(question);
        }
    }

    public async Task CloseAsync()
    {
        await closing.CancelAsync();
        await Task.WhenAll(workers.Values.Select((PlaceWorker worker) => worker.Closed));
    }

    public async ValueTask DisposeAsync()
    {
        await CloseAsync();
        closing.Dispose();
    }

    private PlaceWorker Make(Place place)
    {
        BotTiming its = place.Kind == PlaceKind.Practice ? practice : timing;
        return new PlaceWorker(place, its, services);
    }
}
