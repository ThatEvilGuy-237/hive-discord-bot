using System.Collections.Concurrent;
using Discord;
using Discord.Net;
using Discord.Webhook;
using Discord.WebSocket;
using HiveBot.DiscordNet.Lines;
using HiveBot.Hive;
using Microsoft.Extensions.Logging;

namespace HiveBot.DiscordNet.Rooms;

public sealed class OwnFaces(
    WhereDiscordIs where,
    KnownAgents agents,
    IAgentPictures pictures,
    EngineStorage storage,
    ILogger<OwnFaces> log) : IStore
{
    private const string Name = "faces";

    private readonly ConcurrentDictionary<FaceSpot, Face> faces = new ConcurrentDictionary<FaceSpot, Face>();
    private IReadOnlySet<ulong> ours = new HashSet<ulong>();

    public bool AreOn { get; set; }

    public async Task LoadAsync(CancellationToken stop)
    {
        ours = await storage.ReadAsync<HashSet<ulong>>(Name, stop) ?? [];
    }

    public bool IsOurs(ulong webhook)
    {
        return ours.Contains(webhook);
    }

    public async Task<DiscordWebhookClient?> FindAsync(IMessageChannel channel, string agent, CancellationToken stop)
    {
        IIntegrationChannel? home = FindHome(channel);
        if (!AreOn || home is null)
        {
            return null;
        }

        string name = agents.NameOf(agent).Shorten(DiscordLimits.WebhookName);
        string? mark = pictures.MarkOf(agent);
        FaceSpot spot = new FaceSpot(home.Id, agent);
        bool isKnown = faces.TryGetValue(spot, out Face? face) && face.Name == name && face.Mark == mark;
        if (!isKnown)
        {
            face = new Face(name, mark, await TryMakingAsync(home, agent, name, stop));
            faces[spot] = face;
        }

        return face!.Client;
    }

    public void Forget(IMessageChannel channel, string agent)
    {
        IIntegrationChannel? home = FindHome(channel);
        if (home is not null)
        {
            faces.TryRemove(new FaceSpot(home.Id, agent), out _);
        }
    }

    private static IIntegrationChannel? FindHome(IMessageChannel channel)
    {
        IChannel home = channel is SocketThreadChannel thread ? thread.ParentChannel : channel;
        return home as IIntegrationChannel;
    }

    private static MemoryStream? Open(byte[]? picture)
    {
        return picture is null ? null : new MemoryStream(picture);
    }

    private async Task<DiscordWebhookClient?> TryMakingAsync(IIntegrationChannel home, string agent, string name, CancellationToken stop)
    {
        try
        {
            byte[]? picture = await pictures.ReadAsync(agent, stop);
            IWebhook webhook = await FindWebhookAsync(home, name, picture) ?? await MakeWebhookAsync(home, name, picture, stop);
            return new DiscordWebhookClient(webhook.Id, webhook.Token, where.ForOneQuestion());
        }
        catch (HttpException refused) when (!stop.IsCancellationRequested)
        {
            log.LogWarning(refused, "{Agent} cannot have its own face in {Channel}, so the bot speaks for it.", name, home.Name);
            return null;
        }
    }

    private async Task<IWebhook?> FindWebhookAsync(IIntegrationChannel home, string name, byte[]? picture)
    {
        IReadOnlyCollection<IWebhook> webhooks = await home.GetWebhooksAsync();
        IWebhook? known = webhooks.FirstOrDefault((IWebhook webhook) => webhook.Name == name && IsOurs(webhook.Id));
        if (known is not null)
        {
            using MemoryStream? file = Open(picture);
            await known.ModifyAsync((WebhookProperties change) => change.Image = file is null ? null : new Image(file));
        }

        return known;
    }

    private async Task<IWebhook> MakeWebhookAsync(IIntegrationChannel home, string name, byte[]? picture, CancellationToken stop)
    {
        using MemoryStream? file = Open(picture);
        IWebhook made = await home.CreateWebhookAsync(name, file);
        ours = await storage.ChangeAsync<HashSet<ulong>>(Name, (HashSet<ulong>? known) => [.. known ?? [], made.Id], stop);
        return made;
    }

    private sealed record Face(string Name, string? Mark, DiscordWebhookClient? Client);
}
