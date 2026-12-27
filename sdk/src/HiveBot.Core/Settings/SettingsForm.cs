using System.Text.Json;

namespace HiveBot.Settings;

public sealed class SettingsForm
{
    private const string Ending = "Settings";

    private readonly object settings;
    private readonly IReadOnlyDictionary<string, JsonElement> usual;

    public SettingsForm(SettingsSet set, object settings, ISecretProtector secrets)
    {
        this.settings = settings;
        Type = set.Type;
        Title = set.Title;
        Name = MakeName(set.Type.Name);
        All = SettingMaker.MakeAll(settings, secrets);
        usual = All.ToDictionary((SettingField field) => field.Name, ReadNow);
    }

    public Type Type { get; }

    public string? Title { get; }

    public string Name { get; }

    public IReadOnlyList<SettingField> All { get; }

    public JsonElement ShowNow(SettingField field)
    {
        return field.Show(ReadNow(field));
    }

    public JsonElement ShowUsual(SettingField field)
    {
        return field.Show(usual[field.Name]);
    }

    public bool IsChanged(SettingField field)
    {
        return !JsonElement.DeepEquals(ReadNow(field), usual[field.Name]);
    }

    public IReadOnlyDictionary<string, JsonElement> Check(IReadOnlyDictionary<string, JsonElement> given, IPickFinder picks)
    {
        Dictionary<string, JsonElement> right = [];
        foreach ((string name, JsonElement value) in given)
        {
            SettingField? field = Find(name);
            if (field is null)
            {
                throw new SettingRefusedException($"There is no setting called \"{name}\" here.");
            }

            right[name] = field.Check(value, ReadNow(field), picks);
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

    public IReadOnlyList<SettingField> Open(IReadOnlyDictionary<string, JsonElement> saved)
    {
        List<SettingField> misfits = [];
        foreach ((string name, JsonElement value) in saved)
        {
            SettingField? field = Find(name);
            if (field is not null && !field.TryWriting(settings, field.FromSaved(value)))
            {
                misfits.Add(field);
            }
        }

        return misfits;
    }

    public Dictionary<string, JsonElement> SaveChanged()
    {
        IEnumerable<SettingField> changed = All.Where(IsChanged);
        return changed.ToDictionary((SettingField field) => field.Name, (SettingField field) => field.ToSaved(ReadNow(field)));
    }

    private static string MakeName(string type)
    {
        bool endsWithSettings = type.EndsWith(Ending, StringComparison.Ordinal) && type.Length > Ending.Length;
        string name = endsWithSettings ? type[..^Ending.Length] : type;
        return JsonNamingPolicy.KebabCaseLower.ConvertName(name);
    }

    private SettingField? Find(string name)
    {
        return All.FirstOrDefault((SettingField field) => field.Name == name);
    }

    private JsonElement ReadNow(SettingField field)
    {
        return field.Read(settings);
    }
}
