using Hive.Client;
using Hive.Contracts.Agents;
using HiveBot.DiscordNet.Lines;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Hive;
using HiveBot.Host.Live;
using HiveBot.Host.Panel;
using HiveBot.Host.Settings;
using HiveBot.Questions;

namespace HiveBot.Host.Connections;

public sealed class BotConnections(
    SettingsBook book, SecretBox secrets, HiveLine hive, KnownAgents agents, DiscordLine discord, TokenCheck check, OwnFaces faces, QuestionDesk questions, LiveLine live, TimeProvider time)
{
    private static readonly TimeSpan Fresh = TimeSpan.FromSeconds(30);

    private DateTimeOffset askedAt;

    public HiveState Hive { get; private set; } = new HiveState(false, null, null);

    public BotCard? Bot { get; private set; }

    public async Task OpenAsync(CancellationToken stop)
    {
        BotSettings settings = book.Now;
        faces.AreOn = settings.OwnFaces;
        questions.Rule = settings.Answers;
        if (settings.HiveAddress is string address && secrets.Open(settings.HiveKey) is string key)
        {
            hive.Use(new Uri(address), key);
            await TryReadingAgentsAsync(stop);
        }

        if (secrets.Open(settings.DiscordToken) is string token)
        {
            await discord.UseAsync(token);
            Bot = await TryAskingAsync(token, stop);
            live.Tell(LiveNews.Home);
        }
    }

    public async Task UseHiveAsync(string? typed, string? key, CancellationToken stop)
    {
        Uri address = HiveAddress.Read(typed);
        string secret = (key ?? string.Empty).Trim();
        if (secret.Length == 0)
        {
            throw new PanelRefusedException("Paste a key of the Hive.");
        }

        IReadOnlyList<AgentView> found = await AskAsync(address, secret, stop);
        await book.ChangeAsync((BotSettings before) => before with { HiveAddress = address.AbsoluteUri, HiveKey = secrets.Close(secret) }, stop);
        hive.Use(address, secret);
        Know(found, address);
    }

    public async Task LeaveHiveAsync(CancellationToken stop)
    {
        await book.ChangeAsync((BotSettings before) => before with { HiveAddress = null, HiveKey = null }, stop);
        hive.HangUp();
        Hive = new HiveState(false, null, null);
        live.Tell(LiveNews.Home);
    }

    public async Task<IReadOnlyList<AgentView>> ReadAgentsAsync(CancellationToken stop)
    {
        if (hive.IsConnected && book.Now.HiveAddress is string address)
        {
            Know(await hive.ListAgentsAsync(stop), new Uri(address));
        }

        return agents.All;
    }

    public async Task<IReadOnlyList<AgentView>> TryReadingAgentsAsync(CancellationToken stop)
    {
        try
        {
            return await ReadAgentsAsync(stop);
        }
        catch (Exception problem) when (problem is HiveRefusedException or HiveUnreachableException)
        {
            HiveState now = new HiveState(false, book.Now.HiveAddress is string address ? new Uri(address).Host : null, problem.Message);
            bool isNews = now != Hive;
            Hive = now;
            if (isNews)
            {
                live.Tell(LiveNews.Home);
            }

            return agents.All;
        }
    }

    public async Task UseDiscordAsync(string? token, CancellationToken stop)
    {
        string secret = (token ?? string.Empty).Trim();
        BotCard card = await check.AskAsync(secret, stop);
        Bot = card;
        await book.ChangeAsync((BotSettings before) => before with { DiscordToken = secrets.Close(secret) }, stop);
        await discord.UseAsync(secret);
    }

    public Task ConnectAgainAsync(CancellationToken stop)
    {
        return UseDiscordAsync(secrets.Open(book.Now.DiscordToken), stop);
    }

    public async Task<BotCard?> ReadBotAsync(CancellationToken stop)
    {
        if (time.GetUtcNow() - askedAt > Fresh && secrets.Open(book.Now.DiscordToken) is string token)
        {
            Bot = await TryAskingAsync(token, stop) ?? Bot;
        }

        return Bot;
    }

    public void AskAgainSoon()
    {
        askedAt = default;
    }

    public async Task LeaveDiscordAsync(CancellationToken stop)
    {
        await book.ChangeAsync((BotSettings before) => before with { DiscordToken = null }, stop);
        Bot = null;
        await discord.HangUpAsync();
    }

    private static async Task<IReadOnlyList<AgentView>> AskAsync(Uri address, string key, CancellationToken stop)
    {
        try
        {
            using HiveClient client = new HiveClient(address, key);
            return await client.ListAgentsAsync(stop);
        }
        catch (ArgumentException wrong)
        {
            throw new PanelRefusedException(wrong.Message.Split(" (Parameter", 2)[0]);
        }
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

    private void Know(IReadOnlyList<AgentView> found, Uri address)
    {
        HiveState now = new HiveState(true, address.Host, null);
        bool isNews = now != Hive || !found.SequenceEqual(agents.All);
        agents.Replace(found, address);
        Hive = now;
        if (isNews)
        {
            live.Tell(LiveNews.Home);
        }
    }
}
