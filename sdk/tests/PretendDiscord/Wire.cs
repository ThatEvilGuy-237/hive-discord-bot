using System.Net.WebSockets;
using System.Text.Json;
using System.Text.Json.Nodes;
using PretendDiscord.Payloads;
using PretendDiscord.World;

namespace PretendDiscord;

public sealed class Wire
{
    private const int Event = 0;
    private const int Heartbeat = 1;
    private const int Identify = 2;
    private const int Resume = 6;
    private const int Hello = 10;
    private const int HeartbeatHeard = 11;
    private const int UnknownToken = 4004;

    private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
    private WebSocket? socket;
    private int sequence;

    public int? RefusesWith { get; set; }

    public async Task ServeAsync(WebSocket fresh, Town town, string address, CancellationToken stop)
    {
        socket = fresh;
        await SendAsync(new LivePayload(Hello, new HelloPayload(41_250)));
        while (await ReadAsync(fresh, stop) is JsonNode said)
        {
            int kind = (int)said["op"]!;
            if (kind == Heartbeat)
            {
                await SendAsync(new LivePayload(HeartbeatHeard));
            }
            else if (kind == Resume)
            {
                await SendAsync("RESUMED", new Dictionary<string, string>());
            }
            else if (kind == Identify && RefusalOf(said, town) is int code)
            {
                await fresh.CloseAsync((WebSocketCloseStatus)code, "Not allowed", stop);
                return;
            }
            else if (kind == Identify)
            {
                await WelcomeAsync(town, address);
            }
        }
    }

    public Task SendAsync(string type, object data)
    {
        return SendAsync(new LivePayload(Event, data, Interlocked.Increment(ref sequence), type));
    }

    public void Cut()
    {
        socket?.Abort();
    }

    private static async Task<JsonNode?> ReadAsync(WebSocket from, CancellationToken stop)
    {
        using MemoryStream whole = new MemoryStream();
        byte[] piece = new byte[8192];
        try
        {
            while (true)
            {
                WebSocketReceiveResult got = await from.ReceiveAsync(piece, stop);
                if (got.MessageType == WebSocketMessageType.Close)
                {
                    await from.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, null, stop);
                    return null;
                }

                whole.Write(piece, 0, got.Count);
                if (got.EndOfMessage)
                {
                    return JsonNode.Parse(whole.ToArray());
                }
            }
        }
        catch (Exception gone) when (gone is WebSocketException or OperationCanceledException)
        {
            return null;
        }
    }

    private int? RefusalOf(JsonNode said, Town town)
    {
        string? token = (string?)said["d"]!["token"];
        return token == town.Token ? RefusesWith : UnknownToken;
    }

    private async Task WelcomeAsync(Town town, string address)
    {
        IReadOnlyList<SleepingServerPayload> sleeping = [.. town.Servers.Select((Server server) => new SleepingServerPayload(server.Id, true))];
        await SendAsync("READY", new ReadyPayload(10, town.Bot.User, sleeping, "pretend-session", address, town.Application, []));
        foreach (Server server in town.Servers)
        {
            await SendAsync("GUILD_CREATE", server.Describe(town.Bot));
        }
    }

    private async Task SendAsync(LivePayload message)
    {
        if (socket is not { State: WebSocketState.Open } line)
        {
            throw new InvalidOperationException("Nobody listens to the pretend Discord.");
        }

        await gate.WaitAsync();
        try
        {
            await line.SendAsync(JsonSerializer.SerializeToUtf8Bytes(message, Wording.Options), WebSocketMessageType.Text, true, CancellationToken.None);
        }
        finally
        {
            gate.Release();
        }
    }
}
