using Microsoft.Extensions.Logging;

namespace HiveBot.Speaking;

public sealed class RoomSpeaker(Place place, PlaceDiary diary, ILogger log)
{
    public Task SayAsync(string text, WaitingMessage asked, CancellationToken stop)
    {
        bool isAnAnswer = asked.Wants == Wants.AnAnswer && asked.Message.Id.Length > 0;
        Speech speech = new Speech(text, diary.Agent, isAnAnswer ? asked.Message.Id : null);
        return asked.Room.SayAsync(speech, stop);
    }

    public async Task TrySayingAsync(string text, WaitingMessage asked, CancellationToken stop)
    {
        if (asked.Wants != Wants.AnAnswer)
        {
            return;
        }

        try
        {
            await SayAsync(text, asked, stop);
        }
        catch (Exception problem) when (!stop.IsCancellationRequested)
        {
            log.LogDebug(problem, "Nothing can be said in {Place}.", place.Name);
        }
    }
}
