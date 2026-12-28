using System.Text.Json;
using HiveBot.Channels;
using HiveBot.Host.Panel.Commands;
using HiveBot.Host.Panel.Fields;
using HiveBot.Host.Panel.Practice;
using HiveBot.Host.Panel.Settings;
using HiveBot.Host.Practice;
using HiveBot.Host.Tests.Stage;
using HiveBot.Ids;
using HiveBot.Settings;
using HiveBot.Tests.Stage;
using HiveBot.Tools;

namespace HiveBot.Host.Tests;

public sealed class CommandsPageTests
{
    private const string Commands = "api/commands";
    private static readonly PlaceId Kitchen = new PlaceId("5000000000000000002");
    private static readonly RoleId Hosts = new RoleId("4000000000000000001");

    private static readonly CommandBody Open = new CommandBody(true, WhoMayUse.Everybody, null, null, null);

    [Fact]
    public async Task EveryCommandShowsItsFieldsAndItsSettings()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        CommandsView view = await stage.ReadAsync<CommandsView>(Commands);
        Assert.Equal(["ask", "order", "secret", "close", "break", "about", "forget-me", "listen-again"], view.Commands.Select((CommandCard command) => command.Name));
        Assert.Equal([false, false, false, false, false, true, true, true], view.Commands.Select((CommandCard command) => command.IsAlwaysThere));
        CommandCard order = view.Commands[1];
        Assert.Equal(["what", "how-many = 1", "size = Large", "warm = False"], order.Options.Select((OptionCard option) => option.IsNeeded ? option.Name : $"{option.Name} = {option.Usual}"));
        Assert.Equal(11, order.Settings.Count);
        FieldView most = order.Settings[1];
        Assert.Equal(("most", "Most of one thing", "For one person.", SettingKind.WholeNumber, 1, 10, "5"), (most.Name, most.Title, most.Hint, most.Kind, most.Least, most.Most, most.Value.ToString()));
        Assert.Equal(WhoMayUse.Caretakers, view.Commands[3].Who);
        Assert.Equal(["show_party_list", "bring_to_party"], view.Tools.Select((ToolCard tool) => tool.Name));
        Assert.All(view.Tools, (ToolCard tool) => Assert.True(tool.IsOn));
    }

    [Fact]
    public async Task ARuleAndASettingAreSavedTogetherOrNotAtAll()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        await stage.ConnectAsync();
        CommandBody wish = Open with { Who = WhoMayUse.OneRole, Role = Hosts, OnlyIn = [Kitchen], Settings = Given("""{ "most": 7, "kitchen": "5000000000000000002" }""") };
        CommandCard saved = await stage.AskAsync<CommandCard>(HttpMethod.Put, $"{Commands}/order", wish);
        Assert.Equal((new PickCard(Hosts.Text, "Hosts"), new PickCard(Kitchen.Text, "kitchen")), (saved.Role, saved.OnlyIn.Single()));
        Assert.Equal((7, "kitchen"), (stage.Get<OrderSettings>().Most, stage.Get<OrderSettings>().Kitchen!.Name));

        Assert.Equal("Most of one thing: choose a number from 1 to 10.", await stage.RefusedAsync(HttpMethod.Put, $"{Commands}/order", Open with { IsOn = false, Settings = Given("""{ "most": 99 }""") }));
        Assert.Equal("Choose the role first.", await stage.RefusedAsync(HttpMethod.Put, $"{Commands}/order", Open with { Who = WhoMayUse.OneRole }));
        Assert.Contains("does not see one of these channels", await stage.RefusedAsync(HttpMethod.Put, $"{Commands}/order", Open with { OnlyIn = [new PlaceId("1")] }));
        Assert.Equal("/about is always there, for everybody.", await stage.RefusedAsync(HttpMethod.Put, $"{Commands}/about", Open with { IsOn = false }));
        Assert.Contains("no command /nothing", await stage.RefusedAsync(HttpMethod.Put, $"{Commands}/nothing", Open));

        await stage.RestartAsync();
        await stage.UntilConnectedAsync();
        CommandCard kept = (await stage.ReadAsync<CommandsView>(Commands)).Commands.Single((CommandCard command) => command.Name == "order");
        Assert.Equal((true, WhoMayUse.OneRole, "7", "5"), (kept.IsOn, kept.Who, kept.Settings[1].Value.ToString(), kept.Settings[1].Usual.ToString()));
    }

    [Fact]
    public async Task ASecretStaysInTheBot()
    {
        const string Secret = "pizza-key-0001";
        await using PanelStage stage = await PanelStage.StartAsync();
        CommandCard saved = await stage.AskAsync<CommandCard>(HttpMethod.Put, $"{Commands}/order", Open with { Settings = Given($$"""{ "key": "{{Secret}}" }""") });
        Assert.Equal(JsonValueKind.True, saved.Settings[^1].Value.ValueKind);
        Assert.Equal(Secret, stage.Get<OrderSettings>().Key);
        Assert.DoesNotContain(Secret, await stage.Client.GetStringAsync(Commands));
        Assert.DoesNotContain(Secret, await File.ReadAllTextAsync(Path.Combine(stage.Folder, "own-settings.json")));
        await stage.RestartAsync();
        Assert.Equal(Secret, stage.Get<OrderSettings>().Key);
    }

    [Fact]
    public async Task AToolThatIsOffIsNotGivenToAnAgent()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        await stage.ConnectToTheHiveAsync();
        ToolCard saved = await stage.AskAsync<ToolCard>(HttpMethod.Put, "api/tools/bring_to_party", new ToolBody(false, null));
        Assert.False(saved.IsOn);
        await stage.DoAsync(HttpMethod.Put, "api/practice", new PracticeBody("raven", SpeakWay.WhenAsked));
        await stage.DoAsync(HttpMethod.Post, "api/practice/lines", new PracticeWords("Mira", "I bring crisps", true));
        await stage.ReadUntilAsync("api/practice", (PracticeView view) => view.Lines.Count == 2);
        string run = Assert.Single(stage.Hive.Asked, (string text) => text.StartsWith("POST /api/v1/agents/raven/runs", StringComparison.Ordinal));
        Assert.Contains("show_party_list", run);
        Assert.DoesNotContain("bring_to_party", run);
    }

    [Fact]
    public async Task WithoutAskingFirstNoToolNeedsAYes()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        await stage.ConnectToTheHiveAsync();
        await stage.DoAsync(HttpMethod.Put, "api/practice", new PracticeBody("raven", SpeakWay.WhenAsked));
        Assert.True((await stage.ReadAsync<SettingsView>("api/settings")).AsksFirst);
        Assert.True((await ReadToolAsync(stage)).AsksFirst);
        Assert.Contains("\"changesSomething\":true", await BringCrispsAsync(stage, 1));

        Assert.False((await stage.AskAsync<SettingsView>(HttpMethod.Put, "api/settings/asking", new AskingBody(false))).AsksFirst);
        Assert.False((await ReadToolAsync(stage)).AsksFirst);
        Assert.DoesNotContain("\"changesSomething\":true", await BringCrispsAsync(stage, 2));

        await stage.RestartAsync();
        Assert.False((await stage.ReadAsync<SettingsView>("api/settings")).AsksFirst);
        Assert.False(stage.Get<ToolRegistry>().AsksFirst);
    }

    [Fact]
    public async Task TheBotsOwnWordsCanBeInAnotherLanguage()
    {
        await using PanelStage stage = await PanelStage.StartAsync();
        SettingsFormsView view = await stage.ReadAsync<SettingsFormsView>("api/settings-forms");
        Assert.Equal(["How patient it is", "What the bot itself says"], view.All.Select((SettingsCard card) => card.Title));
        FieldView pause = view.All[0].Settings[0];
        Assert.Equal((SettingKind.Time, "20", 3), (pause.Kind, pause.Value.ToString(), pause.Least));
        SettingsCard saved = await stage.AskAsync<SettingsCard>(HttpMethod.Put, "api/settings-forms/bot-words", Given("""{ "wentWrong": "Dat ging mis." }"""));
        Assert.Equal("Dat ging mis.", saved.Settings.Single((FieldView field) => field.Name == "wentWrong").Value.ToString());
        await stage.DoAsync(HttpMethod.Post, "api/practice/lines", new PracticeWords("Mira", "/break", false));
        PracticeView practice = await stage.ReadUntilAsync("api/practice", (PracticeView view) => view.Lines.Count == 2);
        Assert.Equal("Dat ging mis.", practice.Lines[1].Text);
        Assert.Contains("no settings called", await stage.RefusedAsync(HttpMethod.Put, "api/settings-forms/nothing", Given("{}")));
    }

    private static Dictionary<string, JsonElement> Given(string json)
    {
        return JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)!;
    }

    private static async Task<ToolCard> ReadToolAsync(PanelStage stage)
    {
        CommandsView view = await stage.ReadAsync<CommandsView>(Commands);
        return view.Tools.Single((ToolCard tool) => tool.Name == "bring_to_party");
    }

    private static async Task<string> BringCrispsAsync(PanelStage stage, int times)
    {
        await stage.DoAsync(HttpMethod.Post, "api/practice/lines", new PracticeWords("Mira", "I bring crisps", true));
        await stage.ReadUntilAsync("api/practice", (PracticeView view) => view.Lines.Count == times * 2);
        return stage.Hive.Asked.Last((string text) => text.StartsWith("POST /api/v1/agents/raven/runs", StringComparison.Ordinal));
    }
}
