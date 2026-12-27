using HiveBot.DiscordNet.Lines;
using HiveBot.Host.Live;
using HiveBot.Host.Settings;

namespace HiveBot.Host.Connections;

public sealed class DiscordConnection(
    BotSettingsStore settings,
    SecretBox secrets,
    DiscordLine line,
    TokenCheck check,
    LiveLine live,
    TimeProvider time)
{
    private static readonly TimeSpan AsksAgainAfter = TimeSpan.FromSeconds(30);

    private DateTimeOffset askedAt;

    public BotCard? Bot { get; private set; }

    private string? Token => secrets.Open(settings.Now.DiscordToken);

    public async Task OpenAsync(CancellationToken stop)
    {
        string? token = Token;
        if (token is null)
        {
            return;
        }

        await line.UseAsync(token);
        Bot = await TryAskingAsync(token, stop);
        live.Tell(LiveNews.Home);
    }

    public async Task UseAsync(string? typed, CancellationToken stop)
    {
        string token = (typed ?? string.Empty).Trim();
        Bot = await check.AskAsync(token, stop);
        await settings.ChangeAsync((BotSettings before) => before with { DiscordToken = secrets.Close(token) }, stop);
        await line.UseAsync(token);
    }

    public Task ConnectAgainAsync(CancellationToken stop)
    {
        return UseAsync(Token, stop);
    }

    public async Task LeaveAsync(CancellationToken stop)
    {
        await settings.ChangeAsync((BotSettings before) => before with { DiscordToken = null }, stop);
        Bot = null;
        await line.HangUpAsync();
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
