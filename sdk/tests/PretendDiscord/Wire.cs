using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace PretendDiscord;

public sealed class Wire
{
    private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
    private WebSocket? socket;
    private int sequence;

    public bool IsReady { get; private set; }

    public int? RefusesWith { get; set; }

    public int Identified { get; private set; }

    public async Task ServeAsync(WebSocket fresh, Town town, string address, CancellationToken stop)
    {
        socket = fresh;
        IsReady = false;
        await SendAsync(new JsonObject { ["op"] = 10, ["d"] = new JsonObject { ["heartbeat_interval"] = 41_250 } });
        while (await ReadAsync(fresh, stop) is JsonNode said)
        {
            switch ((int)said["op"]!)
            {
                case 1:
                    await SendAsync(new JsonObject { ["op"] = 11 });
                    break;
                case 2 when RefusesWith is int code:
                    await fresh.CloseAsync((WebSocketCloseStatus)code, "Not allowed", stop);
                    return;
                case 2 when !Knows(said, town):
                    await fresh.CloseAsync((WebSocketCloseStatus)4004, "Authentication failed.", stop);
                    return;
                case 2:
                    Identified += 1;
                    await WelcomeAsync(town, address);
                    break;
                case 6:
                    await SendAsync("RESUMED", new JsonObject());
                    IsReady = true;
                    break;
            }
        }
    }

    public Task SendAsync(string type, JsonObject data)
    {
        return SendAsync(new JsonObject { ["op"] = 0, ["s"] = Interlocked.Increment(ref sequence), ["t"] = type, ["d"] = data });
    }

    public void Cut()
    {
        IsReady = false;
        socket?.Abort();
    }

    private static bool Knows(JsonNode said, Town town)
    {
        JsonNode? token = said["d"]!["token"];
        return token is not null && (string?)token == town.Token;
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

    private async Task WelcomeAsync(Town town, string address)
    {
        JsonArray servers = [.. town.Servers.Select((World.Server server) => (JsonNode)new JsonObject { ["id"] = server.Id, ["unavailable"] = true })];
        await SendAsync("READY", new JsonObject
        {
            ["v"] = 10,
            ["user"] = town.Bot.User,
            ["guilds"] = servers,
            ["session_id"] = "pretend-session",
            ["resume_gateway_url"] = address,
            ["application"] = new JsonObject { ["id"] = town.Bot.Id, ["flags"] = town.Flags },
            ["private_channels"] = new JsonArray(),
        });
        foreach (World.Server server in town.Servers)
        {
            await SendAsync("GUILD_CREATE", server.Describe(town.Bot));
        }

        IsReady = true;
    }

    private async Task SendAsync(JsonObject message)
    {
        if (socket is not { State: WebSocketState.Open } line)
        {
            throw new InvalidOperationException("Nobody listens to the pretend Discord.");
        }

        await gate.WaitAsync();
        try
        {
            await line.SendAsync(Encoding.UTF8.GetBytes(message.ToJsonString(JsonSerializerOptions.Web)), WebSocketMessageType.Text, true, CancellationToken.None);
        }
        finally
        {
            gate.Release();
        }
    }
}
