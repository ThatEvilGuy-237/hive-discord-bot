using System.Text.Json;
using HiveBot.Host.Connections;
using HiveBot.Host.Panel.Choices;
using HiveBot.Host.Panel.Fields;
using HiveBot.Settings;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Settings;

[ApiController]
[Route("api/settings-forms")]
public sealed class SettingsFormsController(SettingsFormStore forms, PickFinder picks, AvailableChoicesReader available) : ControllerBase
{
    [HttpGet]
    public async Task<SettingsFormsView> List(CancellationToken stop)
    {
        AvailableChoices choices = await available.ReadAsync(stop);
        IEnumerable<SettingsForm> ofTheWholeBot = forms.All.Where((SettingsForm form) => form.Title is not null);
        return new SettingsFormsView([.. ofTheWholeBot.OrderBy(IsOfTheEngine).Select(Describe)], choices.Servers, choices.Agents);
    }

    [HttpPut("{name}")]
    public async Task<SettingsCard> Save(string name, IReadOnlyDictionary<string, JsonElement> given, CancellationToken stop)
    {
        SettingsForm form = forms.Find(name) ?? throw new PanelRefusedException($"There are no settings called \"{name}\".");
        IReadOnlyDictionary<string, JsonElement> right = form.Check(given, picks);
        await forms.SaveAsync(form, right, stop);
        return Describe(form);
    }

    private static bool IsOfTheEngine(SettingsForm form)
    {
        return form.Type.Assembly == typeof(BotWords).Assembly;
    }

    private static SettingsCard Describe(SettingsForm form)
    {
        return new SettingsCard(form.Name, form.Title ?? form.Name, FieldView.AllOf(form));
    }
}
