using Discord;
using Discord.Net.Rest;
using Discord.Rest;
using Discord.WebSocket;

namespace HiveBot.DiscordNet.Connection;

public sealed record DiscordAddress(Uri? Api, string? Gateway)
{
    private const GatewayIntents Needed =
        GatewayIntents.Guilds | GatewayIntents.GuildMessages | GatewayIntents.DirectMessages | GatewayIntents.MessageContent;

    public static DiscordAddress Real { get; } = new DiscordAddress(null, null);

    public DiscordSocketConfig MakeSocketConfig()
    {
        DiscordSocketConfig config = new DiscordSocketConfig();
        config.GatewayIntents = Needed;
        config.LogGatewayIntentWarnings = false;
        config.UseInteractionSnowflakeDate = false;
        config.GatewayHost = Gateway;
        SetAddress(config);
        return config;
    }

    public DiscordRestConfig MakeRestConfig()
    {
        DiscordRestConfig config = new DiscordRestConfig();
        SetAddress(config);
        return config;
    }

    private void SetAddress(DiscordRestConfig config)
    {
        config.DefaultRetryMode = RetryMode.RetryRatelimit;
        if (Api is not null)
        {
            config.RestClientProvider = (string _) => DefaultRestClientProvider.Instance(Api.AbsoluteUri);
        }
    }
}
