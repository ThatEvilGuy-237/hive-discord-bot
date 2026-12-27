using System.Text.Json;

namespace HiveBot.Settings;

public sealed class SavedSettings : Dictionary<string, Dictionary<string, JsonElement>>
{
    public IReadOnlyDictionary<string, JsonElement> Of(OwnSettings settings)
    {
        return TryGetValue(settings.Name, out Dictionary<string, JsonElement>? saved) ? saved : [];
    }

    public SavedSettings With(OwnSettings settings)
    {
        this[settings.Name] = settings.KeepChanged();
        return this;
    }
}
