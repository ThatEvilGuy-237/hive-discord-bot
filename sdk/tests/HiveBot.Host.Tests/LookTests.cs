using System.Net;
using HiveBot.Host.Look;
using HiveBot.Host.Panel.Look;
using HiveBot.Host.Tests.Stage;

namespace HiveBot.Host.Tests;

public sealed class LookTests
{
    private const string Look = "api/look";
    private const string Styles = "design.css";
    private const string Icon = "icons/icon-192.png";
    private const string Mark = """<svg><path fill="var(--color-accent, #ffb53e)" stroke="var(--color-on-accent, #2b1703)"/></svg>""";
    private const string Manifest = """{ "theme_color": "var(--color-bg, #1a1428)" }""";

    private static readonly Design Morning = new Design("light", "#2f5fe0", "#ffffff", "Space Grotesk", 12, 1);
    private static readonly byte[] Drawn = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1];

    [Fact]
    public async Task ASavedLookIsForEverybodyAndIsStillThereTomorrow()
    {
        await using PanelStage stage = await StartAsync();
        Assert.Equal(new LookView(null, null, null), await stage.ReadAsync<LookView>(Look));
        Assert.Equal(["", """<svg><path fill="#ffb53e" stroke="#2b1703"/></svg>""", """{ "theme_color": "#1a1428" }"""], await SeenByAVisitorAsync(stage));

        Assert.Equal(new LookView(Morning, "0.1.0", null), await stage.AskAsync<LookView>(HttpMethod.Put, Look, Wish()));
        await stage.RestartAsync();
        string[] seen = await SeenByAVisitorAsync(stage);
        Assert.Equal(":root:root{color-scheme:light;--color-accent:#2f5fe0;--color-on-accent:#ffffff;--color-bg:#f3f3f3;--font-family:\"Space Grotesk\", system-ui;}", seen[0]);
        Assert.Equal(["""<svg><path fill="#2f5fe0" stroke="#ffffff"/></svg>""", """{ "theme_color": "#f3f3f3" }"""], seen[1..]);
        using HttpClient visitor = stage.Visit();
        await stage.RefusedAsync(HttpMethod.Get, Look, null, visitor, HttpStatusCode.Unauthorized);
        await stage.RefusedAsync(HttpMethod.Put, Look, Wish(), visitor, HttpStatusCode.Unauthorized);

        await stage.DoAsync(HttpMethod.Delete, Look);
        Assert.Empty((await SeenByAVisitorAsync(stage))[0]);
        Assert.False(File.Exists(Path.Combine(stage.Folder, "look.json")));
    }

    [Theory]
    [InlineData("--color-bg", "#fff;} body{display:none")]
    [InlineData("--color-bg", "url(https://elsewhere.example/a.png)")]
    [InlineData("--color-bg", "URL('//elsewhere.example')")]
    [InlineData("--color-bg", "</style>")]
    [InlineData("--color-bg", "")]
    [InlineData("color", "#ffffff")]
    [InlineData("--x}", "#ffffff")]
    public async Task OnlyColoursAndSizesCanBeInALook(string name, string value)
    {
        await using PanelStage stage = await StartAsync();
        Dictionary<string, string> tokens = Tokens();
        tokens[name] = value;
        Assert.Contains("cannot wear this", await stage.RefusedAsync(HttpMethod.Put, Look, new SavedLook(Morning, "0.1.0", tokens)));
        Assert.Contains("cannot wear this", await stage.RefusedAsync(HttpMethod.Put, Look, new SavedLook(Morning with { Accent = value + name }, "0.1.0", Tokens())));
        Assert.Contains("cannot wear this", await stage.RefusedAsync(HttpMethod.Put, Look, new SavedLook(Morning with { Mode = "sepia" }, "0.1.0", Tokens())));
        Assert.Empty((await SeenByAVisitorAsync(stage))[0]);
    }

    [Fact]
    public async Task TheBrowserDrawsTheIconsAndAnOwnPictureWins()
    {
        await using PanelStage stage = await StartAsync();
        using HttpClient visitor = stage.Visit();
        Assert.Equal(HttpStatusCode.NotFound, (await visitor.GetAsync(Icon)).StatusCode);
        await stage.DoAsync(HttpMethod.Put, "api/look/icons", Icons("icon-192", Drawn));
        Assert.Equal("1a2b", (await stage.ReadAsync<LookView>(Look)).Icons);
        Assert.Equal(Drawn, await visitor.GetByteArrayAsync(Icon));

        Assert.Contains("not the icons", await stage.RefusedAsync(HttpMethod.Put, "api/look/icons", Icons("../settings", Drawn)));
        Assert.Contains("is a PNG", await stage.RefusedAsync(HttpMethod.Put, "api/look/icons", Icons("icon-512", [1, 2, 3])));
        await stage.RefusedAsync(HttpMethod.Put, "api/look/icons", Icons("icon-192", Drawn), visitor, HttpStatusCode.Unauthorized);

        byte[] own = [.. Drawn, 2, 3];
        await File.WriteAllBytesAsync(Path.Combine(stage.Panel, Icon), own);
        Assert.Equal(own, await visitor.GetByteArrayAsync(Icon));
    }

    private static async Task<PanelStage> StartAsync()
    {
        PanelStage stage = await PanelStage.StartAsync();
        Directory.CreateDirectory(Path.Combine(stage.Panel, "icons"));
        await File.WriteAllTextAsync(Path.Combine(stage.Panel, "icons", "icon.svg"), Mark);
        await File.WriteAllTextAsync(Path.Combine(stage.Panel, "manifest.webmanifest"), Manifest);
        return stage;
    }

    private static async Task<string[]> SeenByAVisitorAsync(PanelStage stage)
    {
        using HttpClient visitor = stage.Visit();
        return [await visitor.GetStringAsync(Styles), await visitor.GetStringAsync("icons/icon.svg"), await visitor.GetStringAsync("manifest.webmanifest")];
    }

    private static SavedLook Wish()
    {
        return new SavedLook(Morning, "0.1.0", Tokens());
    }

    private static Dictionary<string, string> Tokens()
    {
        Dictionary<string, string> tokens = new Dictionary<string, string>();
        tokens["--color-accent"] = Morning.Accent;
        tokens["--color-on-accent"] = "#ffffff";
        tokens["--color-bg"] = "#f3f3f3";
        tokens["--font-family"] = "\"Space Grotesk\", system-ui";
        return tokens;
    }

    private static AppIcons Icons(string name, byte[] picture)
    {
        Dictionary<string, byte[]> pictures = new Dictionary<string, byte[]>();
        pictures[name] = picture;
        return new AppIcons("1a2b", pictures);
    }
}
