using System.Collections.Concurrent;
using Discord;
using Discord.Net;
using Discord.Webhook;
using Discord.WebSocket;
using HiveBot.DiscordNet.Connection;
using HiveBot.Hive;
using HiveBot.Ids;
using HiveBot.Storage;
using Microsoft.Extensions.Logging;

namespace HiveBot.DiscordNet.Rooms;

public sealed class AgentWebhooks(
    DiscordAddress address,
    KnownAgents agents,
    IAgentPictures pictures,
    EngineStorage storage,
    ILogger<AgentWebhooks> log) : IStore
{
    private const string Name = "faces";

    private readonly ConcurrentDictionary<WebhookKey, KnownWebhook> byKey = new ConcurrentDictionary<WebhookKey, KnownWebhook>();
    private IReadOnlySet<ulong> ours = new HashSet<ulong>();

    public bool IsOn { get; set; }

    public async Task LoadAsync(CancellationToken stop)
    {
        ours = await storage.ReadAsync<HashSet<ulong>>(Name, stop) ?? [];
    }

    public bool IsOurs(ulong webhook)
    {
        return ours.Contains(webhook);
    }

    public async Task<DiscordWebhookClient?> FindAsync(IMessageChannel channel, AgentId agent, CancellationToken stop)
    {
        IIntegrationChannel? home = FindHome(channel);
        if (!IsOn || home is null)
        {
            return null;
        }

        string name = agents.NameOf(agent).Shorten(DiscordLimits.WebhookName);
        string? version = pictures.VersionOf(agent);
        WebhookKey key = new WebhookKey(home.Id, agent);
        bool isKnown = byKey.TryGetValue(key, out KnownWebhook? webhook) && webhook.Name == name && webhook.PictureVersion == version;
        if (!isKnown)
        {
            webhook = new KnownWebhook(name, version, await TryMakingAsync(home, agent, name, stop));
            byKey[key] = webhook;
        }

        return webhook!.Client;
    }

    public void Forget(IMessageChannel channel, AgentId agent)
    {
        IIntegrationChannel? home = FindHome(channel);
        if (home is not null)
        {
            byKey.TryRemove(new WebhookKey(home.Id, agent), out _);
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

    private async Task<DiscordWebhookClient?> TryMakingAsync(IIntegrationChannel home, AgentId agent, string name, CancellationToken stop)
    {
        try
        {
            byte[]? picture = await pictures.ReadAsync(agent, stop);
            IWebhook webhook = await FindWebhookAsync(home, name, picture) ?? await MakeWebhookAsync(home, name, picture, stop);
            return new DiscordWebhookClient(webhook.Id, webhook.Token, address.MakeRestConfig());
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

    private sealed record KnownWebhook(string Name, string? PictureVersion, DiscordWebhookClient? Client);
}
