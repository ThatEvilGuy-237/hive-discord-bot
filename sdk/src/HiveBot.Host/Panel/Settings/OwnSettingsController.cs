using System.Text.Json;
using HiveBot.DiscordNet.Servers;
using HiveBot.Host.Connections;
using HiveBot.Host.Panel.Agents;
using HiveBot.Host.Panel.Fields;
using HiveBot.Settings;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Settings;

[ApiController]
[Route("api/own-settings")]
public sealed class OwnSettingsController(OwnSettingsBook book, Picks picks, ServerMap servers, AgentCards agents) : ControllerBase
{
    [HttpGet]
    public OwnSettingsView List()
    {
        IEnumerable<OwnSettings> ofTheBot = book.All.Where((OwnSettings one) => one.Title is not null).OrderBy((OwnSettings one) => one.Type.Assembly == typeof(BotWords).Assembly);
        return new OwnSettingsView([.. ofTheBot.Select(Describe)], servers.Read(), agents.Read());
    }

    [HttpPut("{name}")]
    public async Task<SettingsCard> Save(string name, IReadOnlyDictionary<string, JsonElement> given, CancellationToken stop)
    {
        OwnSettings settings = book.Find(name) ?? throw new PanelRefusedException($"There are no settings called \"{name}\".");
        await book.SaveAsync(settings, settings.Check(given, picks), stop);
        return Describe(settings);
    }

    private static SettingsCard Describe(OwnSettings settings)
    {
        return new SettingsCard(settings.Name, settings.Title ?? settings.Name, FieldView.AllOf(settings));
    }
}
