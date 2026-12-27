using Discord;
using Discord.Rest;

namespace HiveBot.DiscordNet.Connection;

public sealed class TokenCheck(DiscordAddress address)
{
    public async Task<BotCard> AskAsync(string token, CancellationToken stop)
    {
        await using DiscordRestClient client = new DiscordRestClient(address.MakeRestConfig());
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
