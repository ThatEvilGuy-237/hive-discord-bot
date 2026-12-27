using Discord.WebSocket;
using HiveBot.DiscordNet.Connection;
using HiveBot.Speaking;

namespace HiveBot.DiscordNet.Interactions;

public sealed class OpenQuestionResumer(PlaceWorkers workers) : IDiscordHandler
{
    private int timesOnline;

    public Task BeginAsync(DiscordSocketClient client)
    {
        bool isFirstTime = Interlocked.Increment(ref timesOnline) == 1;
        if (isFirstTime)
        {
            workers.ResumeOpenQuestions();
        }

        return Task.CompletedTask;
    }
}
