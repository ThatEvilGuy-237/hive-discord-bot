using System.Text.Json;

namespace HiveBot.Settings;

public sealed class SavedSettings : Dictionary<string, Dictionary<string, JsonElement>>
{
    public IReadOnlyDictionary<string, JsonElement> Of(SettingsForm form)
    {
        return TryGetValue(form.Name, out Dictionary<string, JsonElement>? saved) ? saved : [];
    }

    public SavedSettings With(SettingsForm form)
    {
        this[form.Name] = form.KeepChanged();
        return this;
    }
}
