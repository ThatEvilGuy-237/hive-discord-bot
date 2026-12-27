using HiveBot.Channels;
using HiveBot.Host.Panel.Practice;
using HiveBot.Host.Practice;
using HiveBot.Host.Tests.Stage;

namespace HiveBot.Host.Tests;

public sealed class PracticeTests
{
    private const string Lines = "api/practice/lines";

    [Fact]
    public async Task InThePracticeRoomEverythingWorksWithoutDiscord()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        await stage.ConnectToTheHiveAsync();
        Assert.Equal("Choose an agent first.", await stage.RefusedAsync(HttpMethod.Post, Lines, new PracticeWords("Mira", "hi", true)));
        await stage.DoAsync(HttpMethod.Put, "api/practice", new PracticeBody("raven", SpeakWay.WhenAsked));
        await stage.DoAsync(HttpMethod.Post, Lines, new PracticeWords("Mira", "what a day", false));
        await stage.DoAsync(HttpMethod.Post, Lines, new PracticeWords("Jeff", "raven?", true));
        PracticeView view = await UntilAsync(stage, 3);
        Assert.Equal(["Mira: what a day", "Jeff: raven?", "raven: Kraa."], view.Lines.Select((PracticeLine line) => $"{line.Name}: {line.Text}"));
        Assert.Single(stage.Hive.Asked, (string text) => text.StartsWith("POST /api/v1/agents/raven/channels/practice/lines", StringComparison.Ordinal));
        string run = Assert.Single(stage.Hive.Asked, (string text) => text.StartsWith("POST /api/v1/agents/raven/runs", StringComparison.Ordinal));
        Assert.Contains("\"channel\":\"practice\"", run);
        Assert.Contains("bring_to_party", run);

        await stage.DoAsync(HttpMethod.Post, Lines, new PracticeWords("Kofi", "/order what:tea how-many:2", false));
        view = await UntilAsync(stage, 5);
        Assert.Equal("Kofi: 2 Large tea", view.Lines[4].Text);
        await stage.DoAsync(HttpMethod.Post, Lines, new PracticeWords("Kofi", "/secret @jeff", false));
        view = await UntilAsync(stage, 7);
        Assert.Equal("About Jeff", view.Lines[6].Text);
        Assert.Equal("Nobody in the practice room is called that.", await stage.RefusedAsync(HttpMethod.Post, Lines, new PracticeWords("Nobody", "hi", true)));
        view = await stage.AskAsync<PracticeView>(HttpMethod.Delete, "api/practice");
        Assert.Empty(view.Lines);
        Assert.Contains("DELETE /api/v1/agents/raven/people/practice-mira", stage.Hive.Asked);
    }

    private static Task<PracticeView> UntilAsync(PanelStage stage, int lines)
    {
        return stage.ReadUntilAsync("api/practice", (PracticeView view) => view.Lines.Count >= lines && !view.IsTyping);
    }
}
