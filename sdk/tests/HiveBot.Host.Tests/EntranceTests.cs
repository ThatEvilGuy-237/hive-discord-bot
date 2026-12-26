using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using HiveBot.Host.Entrance;
using HiveBot.Host.Tests.Stage;

namespace HiveBot.Host.Tests;

public sealed class EntranceTests
{
    [Fact]
    public async Task ANewBotOpensOnlyWithTheCodeThatItPrinted()
    {
        await using PanelStage stage = await PanelStage.StartAsync(false);
        Assert.Equal((true, false), await StartAsync(stage.Client));
        await stage.RefusedAsync(stage.Client.GetAsync("api/home"), HttpStatusCode.Unauthorized);
        Assert.Contains("Open the link", await stage.RefusedAsync(BeginAsync(stage.Client, "guess", PanelStage.Password)));
        string code = stage.Get<StartCode>().Text;
        Assert.Contains("at least 10", await stage.RefusedAsync(BeginAsync(stage.Client, code, "short")));
        Assert.Equal(HttpStatusCode.NoContent, (await BeginAsync(stage.Client, code, PanelStage.Password)).StatusCode);
        Assert.Equal((false, true), await StartAsync(stage.Client));
        await stage.GetAsync("api/home");
        using HttpClient somebody = stage.Visit();
        Assert.Contains("a password already", await stage.RefusedAsync(BeginAsync(somebody, code, "another password")));
        Assert.Equal((false, false), await StartAsync(somebody));
    }

    [Fact]
    public async Task ThePasswordOpensItAndAnotherOneEndsEveryVisit()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        using HttpClient phone = stage.Visit();
        Assert.Equal("That is not the password.", await stage.RefusedAsync(SignInAsync(phone, "wrong password")));
        Assert.Equal(HttpStatusCode.NoContent, (await SignInAsync(phone, PanelStage.Password)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await phone.GetAsync("api/home")).StatusCode);
        Assert.Equal("The old password is not right.", await stage.RefusedAsync(ChangeAsync(stage.Client, "wrong", "a new long password")));
        Assert.Equal(HttpStatusCode.NoContent, (await ChangeAsync(stage.Client, PanelStage.Password, "a new long password")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await phone.GetAsync("api/home")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await stage.Client.GetAsync("api/home")).StatusCode);
        await stage.PostAsync("api/sign-out", new JsonObject());
        Assert.Equal(HttpStatusCode.Unauthorized, (await stage.Client.GetAsync("api/home")).StatusCode);
    }

    [Fact]
    public async Task WhoKeepsGuessingHasToWait()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        List<HttpStatusCode> answers = [];
        for (int number = 0; number < 12; number += 1)
        {
            answers.Add((await SignInAsync(stage.Client, $"guess {number}")).StatusCode);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, answers[^1]);
    }

    [Fact]
    public async Task AnotherWebsiteCannotPressTheButtons()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        using HttpRequestMessage forged = new HttpRequestMessage(HttpMethod.Delete, "api/settings/hive");
        forged.Headers.Add("Sec-Fetch-Site", "cross-site");
        await stage.RefusedAsync(stage.Client.SendAsync(forged), HttpStatusCode.Forbidden);
        HttpResponseMessage page = await stage.Client.GetAsync("/");
        Assert.Contains("frame-ancestors 'none'", page.Headers.GetValues("Content-Security-Policy").Single());
        Assert.Contains("not built yet", await page.Content.ReadAsStringAsync());
    }

    private static async Task<(bool IsNew, bool IsSignedIn)> StartAsync(HttpClient client)
    {
        JsonNode view = (await client.GetFromJsonAsync<JsonNode>("api/start"))!;
        return ((bool)view["isNew"]!, (bool)view["isSignedIn"]!);
    }

    private static Task<HttpResponseMessage> BeginAsync(HttpClient client, string code, string password)
    {
        return client.PostAsJsonAsync("api/start", new JsonObject { ["code"] = code, ["password"] = password });
    }

    private static Task<HttpResponseMessage> SignInAsync(HttpClient client, string password)
    {
        return client.PostAsJsonAsync("api/sign-in", new JsonObject { ["password"] = password });
    }

    private static Task<HttpResponseMessage> ChangeAsync(HttpClient client, string old, string fresh)
    {
        return client.PutAsJsonAsync("api/password", new JsonObject { ["old"] = old, ["new"] = fresh });
    }
}
