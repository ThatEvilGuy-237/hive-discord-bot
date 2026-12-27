using Discord.WebSocket;
using HiveBot.DiscordNet.Lines;
using HiveBot.Speaking;

namespace HiveBot.DiscordNet.Hands;

public sealed class OldQuestions(PlaceWorkers workers) : IOnDiscord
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
