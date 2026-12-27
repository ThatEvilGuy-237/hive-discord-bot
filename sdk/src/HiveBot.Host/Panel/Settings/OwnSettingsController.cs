using System.Text.Json;
using HiveBot.Host.Connections;
using HiveBot.Host.Panel.Around;
using HiveBot.Host.Panel.Fields;
using HiveBot.Settings;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Settings;

[ApiController]
[Route("api/own-settings")]
public sealed class OwnSettingsController(SettingsFormStore forms, Picks picks, AroundReader around) : ControllerBase
{
    [HttpGet]
    public async Task<OwnSettingsView> List(CancellationToken stop)
    {
        AroundCards cards = await around.ReadAsync(stop);
        IEnumerable<OwnSettings> ofTheWholeBot = forms.All.Where((OwnSettings settings) => settings.Title is not null);
        return new OwnSettingsView([.. ofTheWholeBot.OrderBy(IsOfTheEngine).Select(Describe)], cards.Servers, cards.Agents);
    }

    [HttpPut("{name}")]
    public async Task<SettingsCard> Save(string name, IReadOnlyDictionary<string, JsonElement> given, CancellationToken stop)
    {
        OwnSettings settings = forms.Find(name) ?? throw new PanelRefusedException($"There are no settings called \"{name}\".");
        IReadOnlyDictionary<string, JsonElement> right = settings.Check(given, picks);
        await forms.SaveAsync(settings, right, stop);
        return Describe(settings);
    }

    private static bool IsOfTheEngine(OwnSettings settings)
    {
        return settings.Type.Assembly == typeof(BotWords).Assembly;
    }

    private static SettingsCard Describe(OwnSettings settings)
    {
        return new SettingsCard(settings.Name, settings.Title ?? settings.Name, FieldView.AllOf(settings));
    }
}
