using System.Collections.Concurrent;
using System.Net.Mime;
using System.Text.Json;
using Hive.Contracts.Agents;
using Hive.Contracts.Channels;
using Hive.Contracts.Runs.Events;
using Hive.Contracts.Shared;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace HiveBot.Host.Tests.Stage;

public sealed class PretendHiveServer : IAsyncDisposable
{
    public const string Key = "hive_made-up-key-for-everything";

    private const string Agents = "/api/v1/agents";
    private const string OnlyTheOwner = "This agent runs on the Claude plan of the owner of this Hive, so it only answers them.";

    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF, 1, 2];

    private readonly WebApplication app;
    private readonly List<AgentView> agents =
    [
        new AgentView("raven", "Old raven", "personal", true, Page: "https://hive.test/c/shift/agents/raven", Picture: Guid.NewGuid()),
        new AgentView("mine", "Mine", Problem: OnlyTheOwner),
    ];

    private PretendHiveServer(WebApplication app)
    {
        this.app = app;
    }

    public string Address => app.Urls.First();

    public ConcurrentQueue<string> Asked { get; } = [];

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
        if (request.Headers.Authorization != $"Bearer {Key}")
        {
            await RefuseAsync(http.Response);
            return;
        }

        using StreamReader reader = new StreamReader(request.Body);
        string body = await reader.ReadToEndAsync();
        string path = request.Path.Value ?? string.Empty;
        Asked.Enqueue($"{request.Method} {path} {body}".Trim());
        if (path == Agents && HttpMethods.IsPost(request.Method))
        {
            NewAgentRequest wish = JsonSerializer.Deserialize<NewAgentRequest>(body, HiveJson.Options)!;
            agents.Add(new AgentView("quiz-master", wish.DisplayName!));
            http.Response.StatusCode = StatusCodes.Status201Created;
            await http.Response.WriteAsJsonAsync(agents[^1], HiveJson.Options);
        }
        else if (path == Agents)
        {
            await http.Response.WriteAsJsonAsync(new Page<AgentView>(agents, null), HiveJson.Options);
        }
        else if (path.EndsWith("/picture", StringComparison.Ordinal))
        {
            http.Response.ContentType = MediaTypeNames.Image.Jpeg;
            await http.Response.Body.WriteAsync(Jpeg);
        }
        else if (path.EndsWith("/runs", StringComparison.Ordinal))
        {
            await TellAsync(http.Response);
        }
        else
        {
            await http.Response.WriteAsJsonAsync(new HeardView(1), HiveJson.Options);
        }
    }

    private static async Task TellAsync(HttpResponse response)
    {
        RunEventView started = new RunEventView();
        started.Type = RunEventTypes.Started;
        started.Run = Guid.NewGuid();
        started.Conversation = Guid.NewGuid();
        started.Position = 1;
        RunEventView completed = new RunEventView();
        completed.Type = RunEventTypes.Completed;
        completed.Run = started.Run;
        completed.Conversation = started.Conversation;
        completed.Position = 2;
        completed.Answer = "Kraa.";
        response.ContentType = MediaTypeNames.Text.EventStream;
        foreach (RunEventView happened in new RunEventView[] { started, completed })
        {
            await response.WriteAsync($"event: {happened.Type}\nid: {happened.Position}\ndata: {JsonSerializer.Serialize(happened, HiveJson.Options)}\n\n");
        }
    }

    private static Task RefuseAsync(HttpResponse response)
    {
        ProblemView problem = new ProblemView("This key does not open anything.", StatusCodes.Status401Unauthorized, "no-key");
        response.StatusCode = StatusCodes.Status401Unauthorized;
        return response.WriteAsJsonAsync(problem, HiveJson.Options, MediaTypeNames.Application.ProblemJson);
    }
}
