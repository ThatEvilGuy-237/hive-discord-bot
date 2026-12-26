using Discord;
using Discord.Net.Rest;
using Discord.Rest;
using Discord.WebSocket;

namespace HiveBot.DiscordNet.Lines;

public sealed record WhereDiscordIs(Uri? Api, string? Gateway)
{
    private const GatewayIntents Needed =
        GatewayIntents.Guilds | GatewayIntents.GuildMessages | GatewayIntents.DirectMessages | GatewayIntents.MessageContent;

    public static WhereDiscordIs Real { get; } = new WhereDiscordIs(null, null);

    public DiscordSocketConfig ForTheLine()
    {
        DiscordSocketConfig config = new DiscordSocketConfig();
        config.GatewayIntents = Needed;
        config.LogGatewayIntentWarnings = false;
        config.UseInteractionSnowflakeDate = false;
        config.GatewayHost = Gateway;
        Point(config);
        return config;
    }

    public DiscordRestConfig ForOneQuestion()
    {
        DiscordRestConfig config = new DiscordRestConfig();
        Point(config);
        return config;
    }

    private void Point(DiscordRestConfig config)
    {
        config.DefaultRetryMode = RetryMode.RetryRatelimit;
        if (Api is not null)
        {
            config.RestClientProvider = (string _) => DefaultRestClientProvider.Instance(Api.AbsoluteUri);
        }
    }
}
