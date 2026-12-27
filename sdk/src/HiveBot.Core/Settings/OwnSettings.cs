using System.Text.Json;

namespace HiveBot.Settings;

public sealed class OwnSettings
{
    private const string Ending = "Settings";

    private readonly object settings;
    private readonly IReadOnlyDictionary<string, JsonElement> usual;

    public OwnSettings(SettingsSet set, object settings, ISeal seal)
    {
        this.settings = settings;
        Type = set.Type;
        Title = set.Title;
        Name = MakeName(set.Type.Name);
        All = SettingMaker.MakeAll(settings, seal);
        usual = All.ToDictionary((OwnSetting setting) => setting.Name, ReadNow);
    }

    public Type Type { get; }

    public string? Title { get; }

    public string Name { get; }

    public IReadOnlyList<OwnSetting> All { get; }

    public JsonElement ShowNow(OwnSetting setting)
    {
        return setting.Show(ReadNow(setting));
    }

    public JsonElement ShowUsual(OwnSetting setting)
    {
        return setting.Show(usual[setting.Name]);
    }

    public bool IsChanged(OwnSetting setting)
    {
        return !JsonElement.DeepEquals(ReadNow(setting), usual[setting.Name]);
    }

    public IReadOnlyDictionary<string, JsonElement> Check(IReadOnlyDictionary<string, JsonElement> given, IPicks picks)
    {
        Dictionary<string, JsonElement> right = [];
        foreach ((string name, JsonElement value) in given)
        {
            OwnSetting? setting = Find(name);
            if (setting is null)
            {
                throw new SettingRefusedException($"There is no setting called \"{name}\" here.");
            }

            right[name] = setting.Check(value, ReadNow(setting), picks);
        }

        return right;
    }

    public void Use(IReadOnlyDictionary<string, JsonElement> right)
    {
        foreach ((string name, JsonElement value) in right)
        {
            Find(name)?.TryWriting(settings, value);
        }
    }

    public IReadOnlyList<OwnSetting> Open(IReadOnlyDictionary<string, JsonElement> saved)
    {
        List<OwnSetting> misfits = [];
        foreach ((string name, JsonElement value) in saved)
        {
            OwnSetting? setting = Find(name);
            if (setting is not null && !setting.TryWriting(settings, setting.Open(value)))
            {
                misfits.Add(setting);
            }
        }

        return misfits;
    }

    public Dictionary<string, JsonElement> KeepChanged()
    {
        IEnumerable<OwnSetting> changed = All.Where(IsChanged);
        return changed.ToDictionary((OwnSetting setting) => setting.Name, (OwnSetting setting) => setting.Keep(ReadNow(setting)));
    }

    private static string MakeName(string type)
    {
        bool endsWithSettings = type.EndsWith(Ending, StringComparison.Ordinal) && type.Length > Ending.Length;
        string name = endsWithSettings ? type[..^Ending.Length] : type;
        return JsonNamingPolicy.KebabCaseLower.ConvertName(name);
    }

    private OwnSetting? Find(string name)
    {
        return All.FirstOrDefault((OwnSetting setting) => setting.Name == name);
    }

    private JsonElement ReadNow(OwnSetting setting)
    {
        return setting.Read(settings);
    }
}
