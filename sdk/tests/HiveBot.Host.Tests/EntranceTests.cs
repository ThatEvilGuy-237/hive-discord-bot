using System.Net;
using HiveBot.Host.Entrance;
using HiveBot.Host.Panel.Start;
using HiveBot.Host.Tests.Stage;
using HiveBot.Tests.Stage;

namespace HiveBot.Host.Tests;

public sealed class EntranceTests
{
    private const string NewPassword = "a new long password";

    [Fact]
    public async Task ANewBotOpensOnlyWithTheCodeThatItPrinted()
    {
        await using PanelStage stage = await PanelStage.StartAsync(false);
        Assert.Equal(new StartView(true, false), await stage.ReadAsync<StartView>("api/start"));
        await stage.RefusedAsync(HttpMethod.Get, "api/home", expected: HttpStatusCode.Unauthorized);
        Assert.Contains("Open the link", await stage.RefusedAsync(HttpMethod.Post, "api/start", new FirstPassword("guess", PanelStage.Password)));
        string code = stage.Get<StartCode>().Text;
        Assert.Contains("at least 10", await stage.RefusedAsync(HttpMethod.Post, "api/start", new FirstPassword(code, "short")));
        await stage.DoAsync(HttpMethod.Post, "api/start", new FirstPassword(code, PanelStage.Password));
        Assert.Equal(new StartView(false, true), await stage.ReadAsync<StartView>("api/start"));
        await stage.DoAsync(HttpMethod.Get, "api/home");
        using HttpClient somebody = stage.Visit();
        Assert.Contains("a password already", await stage.RefusedAsync(HttpMethod.Post, "api/start", new FirstPassword(code, NewPassword), somebody));
        await stage.RefusedAsync(HttpMethod.Get, "api/home", null, somebody, HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ThePasswordOpensItAndAnotherOneEndsEveryVisit()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        using HttpClient phone = stage.Visit();
        Assert.Equal("That is not the password.", await stage.RefusedAsync(HttpMethod.Post, "api/sign-in", new PasswordBody("wrong password"), phone));
        Assert.True((await stage.SendAsync(HttpMethod.Post, "api/sign-in", new PasswordBody(PanelStage.Password), phone)).IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.OK, (await phone.GetAsync("api/home")).StatusCode);
        Assert.Equal("The old password is not right.", await stage.RefusedAsync(HttpMethod.Put, "api/password", new ChangedPassword("wrong", NewPassword)));
        await stage.DoAsync(HttpMethod.Put, "api/password", new ChangedPassword(PanelStage.Password, NewPassword));
        Assert.Equal(HttpStatusCode.Unauthorized, (await phone.GetAsync("api/home")).StatusCode);
        await stage.DoAsync(HttpMethod.Get, "api/home");
        await stage.DoAsync(HttpMethod.Post, "api/sign-out");
        Assert.Equal(HttpStatusCode.Unauthorized, (await stage.Client.GetAsync("api/home")).StatusCode);
    }

    [Fact]
    public async Task WhoKeepsGuessingHasToWait()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        List<HttpStatusCode> answers = [];
        for (int number = 0; number < 12; number += 1)
        {
            answers.Add((await stage.SendAsync(HttpMethod.Post, "api/sign-in", new PasswordBody($"guess {number}"))).StatusCode);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, answers[^1]);
    }

    [Fact]
    public async Task OneFolderIsForOneBotAtATime()
    {
        await using TestFolder data = new TestFolder();
        using (FolderLock? first = FolderLock.Take(data.FullName))
        {
            Assert.NotNull(first);
            Assert.Null(FolderLock.Take(data.FullName));
        }

        using FolderLock? next = FolderLock.Take(data.FullName);
        Assert.NotNull(next);
    }

    [Fact]
    public async Task AnotherWebsiteCannotPressTheButtons()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        using HttpRequestMessage forged = new HttpRequestMessage(HttpMethod.Delete, "api/settings/hive");
        forged.Headers.Add("Sec-Fetch-Site", "cross-site");
        Assert.Equal(HttpStatusCode.Forbidden, (await stage.Client.SendAsync(forged)).StatusCode);
        HttpResponseMessage page = await stage.Client.GetAsync("/");
        Assert.Contains("frame-ancestors 'none'", page.Headers.GetValues("Content-Security-Policy").Single());
        Assert.Contains("not built yet", await page.Content.ReadAsStringAsync());
    }
}
