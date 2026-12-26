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

public sealed class OwnFaces(WhereDiscordIs where, KnownAgents agents, IAgentPictures pictures, [FromKeyedServices(CoreServices.Engine)] BotShelf shelf, ILogger<OwnFaces> log)
{
    private const string Name = "faces";
    private const int LongestName = 80;

    private readonly ConcurrentDictionary<FaceSpot, Face> faces = new ConcurrentDictionary<FaceSpot, Face>();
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

    public async Task<DiscordWebhookClient?> InAsync(IMessageChannel channel, string agent, CancellationToken stop)
    {
        if (!AreOn || HomeOf(channel) is not IIntegrationChannel home)
        {
            return null;
        }

        string name = NameOf(agent);
        string? mark = pictures.MarkOf(agent);
        FaceSpot spot = new FaceSpot(home.Id, agent);
        if (!faces.TryGetValue(spot, out Face? face) || face.Name != name || face.Mark != mark)
        {
            face = new Face(name, mark, await MakeAsync(home, agent, name, stop));
            faces[spot] = face;
        }

        return face.Client;
    }

    public void Lose(IMessageChannel channel, string agent)
    {
        if (HomeOf(channel) is IIntegrationChannel home)
        {
            faces.TryRemove(new FaceSpot(home.Id, agent), out _);
        }
    }

    private static IIntegrationChannel? HomeOf(IMessageChannel channel)
    {
        return channel is SocketThreadChannel thread ? thread.ParentChannel as IIntegrationChannel : channel as IIntegrationChannel;
    }

    private string NameOf(string agent)
    {
        string name = agents.NameOf(agent);
        return name.Length <= LongestName ? name : name[..LongestName];
    }

    private async Task<DiscordWebhookClient?> MakeAsync(IIntegrationChannel home, string agent, string name, CancellationToken stop)
    {
        try
        {
            byte[]? bytes = await pictures.ReadAsync(agent, stop);
            using MemoryStream? picture = bytes is null ? null : new MemoryStream(bytes);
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

    private sealed record Face(string Name, string? Mark, DiscordWebhookClient? Client);
}
