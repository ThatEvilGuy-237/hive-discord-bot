using System.Collections.Concurrent;
using HiveBot.Questions;

namespace HiveBot.Speaking;

public sealed class DeskRoom(DeskHelp help, Manners manners) : IAsyncDisposable
{
    private readonly ConcurrentDictionary<string, PlaceDesk> desks = new ConcurrentDictionary<string, PlaceDesk>();
    private readonly CancellationTokenSource closing = new CancellationTokenSource();
    private readonly Manners practice = Manners.ForPractice();

    public PlaceDesk Of(Place place)
    {
        PlaceDesk desk = desks.GetOrAdd(place.Id, (string _) => new PlaceDesk(place, place.Kind == PlaceKind.Practice ? practice : manners, help));
        desk.Open(closing.Token);
        return desk;
    }

    public void PickUp()
    {
        foreach (OpenQuestion question in help.Questions.All)
        {
            Of(question.Place).PickUp(question);
        }
    }

    public async Task CloseAsync()
    {
        await closing.CancelAsync();
        await Task.WhenAll(desks.Values.Select((PlaceDesk desk) => desk.Closed));
    }

    public async ValueTask DisposeAsync()
    {
        await CloseAsync();
        closing.Dispose();
    }
}
