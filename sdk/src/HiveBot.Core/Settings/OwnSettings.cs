using System.Reflection;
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
        Name = NameOf(set.Type.Name);
        All = [.. set.Type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Select((PropertyInfo one) => SettingMaker.Make(one, settings, seal)).OfType<OwnSetting>()];
        usual = All.ToDictionary((OwnSetting one) => one.Name, (OwnSetting one) => one.Read(settings));
    }

    public Type Type { get; }

    public string? Title { get; }

    public string Name { get; }

    public IReadOnlyList<OwnSetting> All { get; }

    public JsonElement NowOf(OwnSetting one)
    {
        return one.Show(one.Read(settings));
    }

    public JsonElement UsualOf(OwnSetting one)
    {
        return one.Show(usual[one.Name]);
    }

    public bool IsUsual(OwnSetting one)
    {
        return JsonElement.DeepEquals(one.Read(settings), usual[one.Name]);
    }

    public IReadOnlyDictionary<string, JsonElement> Check(IReadOnlyDictionary<string, JsonElement> given, IPicks picks)
    {
        Dictionary<string, JsonElement> right = [];
        foreach ((string name, JsonElement value) in given)
        {
            OwnSetting one = All.FirstOrDefault((OwnSetting known) => known.Name == name) ?? throw new SettingRefusedException($"There is no setting called \"{name}\" here.");
            right[name] = one.Check(value, one.Read(settings), picks);
        }

        return right;
    }

    public void Use(IReadOnlyDictionary<string, JsonElement> right)
    {
        foreach (OwnSetting one in All.Where((OwnSetting one) => right.ContainsKey(one.Name)))
        {
            one.TryWriting(settings, right[one.Name]);
        }
    }

    public IReadOnlyList<OwnSetting> Open(IReadOnlyDictionary<string, JsonElement> kept)
    {
        return [.. All.Where((OwnSetting one) => kept.TryGetValue(one.Name, out JsonElement value) && !one.TryWriting(settings, one.Open(value)))];
    }

    public Dictionary<string, JsonElement> Chosen()
    {
        return All.Where((OwnSetting one) => !IsUsual(one)).ToDictionary((OwnSetting one) => one.Name, (OwnSetting one) => one.Keep(one.Read(settings)));
    }

    private static string NameOf(string type)
    {
        string name = type.EndsWith(Ending, StringComparison.Ordinal) && type.Length > Ending.Length ? type[..^Ending.Length] : type;
        return JsonNamingPolicy.KebabCaseLower.ConvertName(name);
    }
}
