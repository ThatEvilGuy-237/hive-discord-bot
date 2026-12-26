using Discord;
using Discord.Rest;

namespace HiveBot.DiscordNet.Lines;

public sealed class TokenCheck(WhereDiscordIs where)
{
    public async Task<BotCard> AskAsync(string token, CancellationToken stop)
    {
        await using DiscordRestClient client = new DiscordRestClient(where.ForOneQuestion());
        RequestOptions options = new RequestOptions();
        options.CancelToken = stop;
        try
        {
            await client.LoginAsync(TokenType.Bot, token);
            return BotCard.Of(client.CurrentUser, await client.GetApplicationInfoAsync(options));
        }
        catch (Exception problem) when (!stop.IsCancellationRequested)
        {
            throw new DiscordRefusedException(DiscordTroubles.Describe(problem), problem);
        }
    }
}
