using System.Collections.Concurrent;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace HiveBot.Host.Tests.Stage;

public sealed class PretendHiveServer : IAsyncDisposable
{
    public const string Key = "hive_made-up-key-for-everything";

    private readonly WebApplication app;

    private PretendHiveServer(WebApplication app)
    {
        this.app = app;
    }

    public string Address => app.Urls.First();

    public ConcurrentQueue<string> Asked { get; } = [];

    public List<JsonObject> Agents { get; } =
    [
        new JsonObject { ["name"] = "raven", ["displayName"] = "Old raven", ["remembers"] = "personal", ["knowsPeople"] = true, ["careful"] = false, ["page"] = "https://hive.test/c/shift/agents/raven", ["picture"] = "01a2b1d1-438d-769a-a751-2e86c6fe4de0" },
        new JsonObject { ["name"] = "mine", ["displayName"] = "Mine", ["knowsPeople"] = false, ["careful"] = false, ["problem"] = "This agent runs on the Claude plan of the owner of this Hive, so it only answers them." },
    ];

    public static async Task<PretendHiveServer> StartAsync()
    {
        WebApplicationBuilder builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        WebApplication app = builder.Build();
        PretendHiveServer hive = new PretendHiveServer(app);
        app.Run(hive.AnswerAsync);
        await app.StartAsync();
        return hive;
    }

    public async ValueTask DisposeAsync()
    {
        await app.StopAsync();
        await app.DisposeAsync();
    }

    private async Task AnswerAsync(HttpContext http)
    {
        HttpRequest request = http.Request;
        string path = request.Path.Value ?? string.Empty;
        if (request.Headers.Authorization != $"Bearer {Key}")
        {
            await RefuseAsync(http, StatusCodes.Status401Unauthorized, "no-key", "This key does not open anything.");
            return;
        }

        JsonObject? body = request.ContentLength > 0 ? await request.ReadFromJsonAsync<JsonObject>() : null;
        Asked.Enqueue($"{request.Method} {path} {body?.ToJsonString()}".Trim());
        if (path == "/api/v1/agents" && HttpMethods.IsPost(request.Method))
        {
            JsonObject made = new JsonObject { ["name"] = "quiz-master", ["displayName"] = body!["displayName"]!.DeepClone(), ["knowsPeople"] = false, ["careful"] = false };
            Agents.Add(made);
            http.Response.StatusCode = StatusCodes.Status201Created;
            await http.Response.WriteAsJsonAsync(made);
            return;
        }

        if (path == "/api/v1/agents")
        {
            await http.Response.WriteAsJsonAsync(new JsonObject { ["items"] = new JsonArray([.. Agents.Select((JsonObject one) => one.DeepClone())]) });
            return;
        }

        if (path.EndsWith("/picture", StringComparison.Ordinal))
        {
            http.Response.ContentType = "image/jpeg";
            await http.Response.Body.WriteAsync(new byte[] { 0xFF, 0xD8, 0xFF, 1, 2 });
            return;
        }

        if (path.EndsWith("/runs", StringComparison.Ordinal))
        {
            await TellAsync(http);
            return;
        }

        await http.Response.WriteAsJsonAsync(new JsonObject { ["kept"] = 1 });
    }

    private static async Task TellAsync(HttpContext http)
    {
        Guid run = Guid.NewGuid();
        Guid talk = Guid.NewGuid();
        http.Response.ContentType = "text/event-stream";
        await WriteAsync(http, new JsonObject { ["type"] = "run.started", ["run"] = run, ["conversation"] = talk, ["at"] = DateTimeOffset.UtcNow, ["position"] = 1 });
        await WriteAsync(http, new JsonObject { ["type"] = "run.completed", ["run"] = run, ["conversation"] = talk, ["at"] = DateTimeOffset.UtcNow, ["position"] = 2, ["answer"] = "Kraa.", ["ending"] = "answered" });
    }

    private static Task WriteAsync(HttpContext http, JsonObject happened)
    {
        return http.Response.WriteAsync($"event: {(string)happened["type"]!}\nid: {(int)happened["position"]!}\ndata: {happened.ToJsonString()}\n\n");
    }

    private static Task RefuseAsync(HttpContext http, int status, string reason, string title)
    {
        http.Response.StatusCode = status;
        http.Response.ContentType = "application/problem+json";
        return http.Response.WriteAsync(new JsonObject { ["status"] = status, ["title"] = title, ["reason"] = reason }.ToJsonString());
    }
}
