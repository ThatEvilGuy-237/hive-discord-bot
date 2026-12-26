using System.Collections.Concurrent;
using Discord;
using Discord.Net;
using Discord.Webhook;
using Discord.WebSocket;
using HiveBot.DiscordNet.Lines;
using HiveBot.Hive;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HiveBot.DiscordNet.Rooms;

public sealed class OwnFaces(WhereDiscordIs where, KnownAgents agents, FaceBook pictures, [FromKeyedServices(CoreServices.Engine)] BotShelf shelf, ILogger<OwnFaces> log)
{
    private const string Name = "faces";
    private const int LongestName = 80;

    private readonly ConcurrentDictionary<(ulong Channel, string Agent), DiscordWebhookClient?> faces = new ConcurrentDictionary<(ulong Channel, string Agent), DiscordWebhookClient?>();
    private IReadOnlySet<ulong> ours = new HashSet<ulong>();

    public bool AreOn { get; set; }

    public async Task OpenAsync(CancellationToken stop)
    {
        ours = await shelf.ReadAsync<HashSet<ulong>>(Name, stop) ?? [];
    }

    public bool IsOurs(ulong webhook)
    {
        return ours.Contains(webhook);
    }

    public void LookAgain()
    {
        faces.Clear();
    }

    public async Task<DiscordWebhookClient?> InAsync(IMessageChannel channel, string agent, CancellationToken stop)
    {
        if (!AreOn || HomeOf(channel) is not IIntegrationChannel home)
        {
            return null;
        }

        if (!faces.TryGetValue((home.Id, agent), out DiscordWebhookClient? face))
        {
            face = await MakeAsync(home, agent, stop);
            faces[(home.Id, agent)] = face;
        }

        return face;
    }

    public void Lose(IMessageChannel channel, string agent)
    {
        if (HomeOf(channel) is IIntegrationChannel home)
        {
            faces.TryRemove((home.Id, agent), out _);
        }
    }

    private static IIntegrationChannel? HomeOf(IMessageChannel channel)
    {
        return channel is SocketThreadChannel thread ? thread.ParentChannel as IIntegrationChannel : channel as IIntegrationChannel;
    }

    private async Task<DiscordWebhookClient?> MakeAsync(IIntegrationChannel home, string agent, CancellationToken stop)
    {
        string name = agents.NameOf(agent);
        name = name.Length <= LongestName ? name : name[..LongestName];
        try
        {
            using Stream? picture = pictures.Open(agent);
            IWebhook? face = (await home.GetWebhooksAsync()).FirstOrDefault((IWebhook one) => ours.Contains(one.Id) && one.Name == name);
            if (face is null)
            {
                face = await home.CreateWebhookAsync(name, picture);
                ours = await shelf.ChangeAsync<HashSet<ulong>>(Name, (HashSet<ulong>? known) => [.. known ?? [], face.Id], stop);
            }
            else
            {
                await face.ModifyAsync((WebhookProperties change) => change.Image = picture is null ? null : new Image(picture));
            }

            return new DiscordWebhookClient(face.Id, face.Token, where.ForOneQuestion());
        }
        catch (HttpException refused) when (!stop.IsCancellationRequested)
        {
            log.LogWarning(refused, "{Agent} cannot have its own face in {Channel}, so the bot speaks for it.", name, home.Name);
            return null;
        }
    }
}
