using HiveBot.Listening;

namespace HiveBot.Commands.Standard;

public sealed class ListenAgainCommand(Talk talk, OptedOutPeople optedOut, BotWords words)
{
    [Command("listen-again", "You may hear me again when I talk to others", OnlyForYou = true)]
    public async Task<string> ListenAgain(CancellationToken stop)
    {
        await optedOut.RemoveAsync(talk.Person.Id, stop);
        return words.ListensAgain;
    }
}
