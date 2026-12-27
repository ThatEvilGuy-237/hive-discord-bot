using HiveBot.DiscordNet.Connection;
using HiveBot.Host.Live;
using HiveBot.Host.Settings;

namespace HiveBot.Host.Connections;

public sealed class DiscordConnection(
    BotSettingsStore settings,
    SecretProtector secrets,
    DiscordGateway gateway,
    TokenCheck check,
    LiveUpdates live,
    TimeProvider time)
{
    private static readonly TimeSpan AsksAgainAfter = TimeSpan.FromSeconds(30);

    private DateTimeOffset askedAt;

    public BotCard? Bot { get; private set; }

    private string? Token => secrets.Unprotect(settings.Now.DiscordToken);

    public async Task ConnectWithSavedTokenAsync(CancellationToken stop)
    {
        string? token = Token;
        if (token is null)
        {
            return;
        }

        await gateway.ConnectAsync(token);
        Bot = await TryAskingAsync(token, stop);
        live.Tell(LiveNews.Home);
    }

    public async Task ConnectAsync(string? typed, CancellationToken stop)
    {
        string token = (typed ?? string.Empty).Trim();
        Bot = await check.AskAsync(token, stop);
        await settings.ChangeAsync((BotSettings before) => before with { DiscordToken = secrets.Protect(token) }, stop);
        await gateway.ConnectAsync(token);
    }

    public Task ConnectAgainAsync(CancellationToken stop)
    {
        return ConnectAsync(Token, stop);
    }

    public async Task DisconnectAsync(CancellationToken stop)
    {
        await settings.ChangeAsync((BotSettings before) => before with { DiscordToken = null }, stop);
        Bot = null;
        await gateway.DisconnectAsync();
    }

    public async Task<BotCard?> ReadBotAsync(CancellationToken stop)
    {
        string? token = Token;
        bool isOld = time.GetUtcNow() - askedAt > AsksAgainAfter;
        if (isOld && token is not null)
        {
            Bot = await TryAskingAsync(token, stop) ?? Bot;
        }

        return Bot;
    }

    public void AskAgainSoon()
    {
        askedAt = default;
    }

    private async Task<BotCard?> TryAskingAsync(string token, CancellationToken stop)
    {
        askedAt = time.GetUtcNow();
        try
        {
            return await check.AskAsync(token, stop);
        }
        catch (DiscordRefusedException)
        {
            return null;
        }
    }
}
