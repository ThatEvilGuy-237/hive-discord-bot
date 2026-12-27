using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HiveBot.Settings;

public sealed class SettingsFormStore : IStore, IChanges
{
    private const string Name = "own-settings";

    private readonly EngineStorage storage;
    private readonly ILogger<SettingsFormStore> log;
    private readonly Dictionary<Type, OwnSettings> byOwner = [];

    public SettingsFormStore(EngineStorage storage, IEnumerable<SettingsSet> sets, IServiceProvider services, ISeal seal, ILogger<SettingsFormStore> log)
    {
        this.storage = storage;
        this.log = log;
        IReadOnlyList<SettingsSet> given = [.. sets];
        IEnumerable<SettingsSet> eachOnce = given.OrderBy((SettingsSet set) => set.Title is null).DistinctBy((SettingsSet set) => set.Type);
        All = [.. eachOnce.Select((SettingsSet set) => new OwnSettings(set, services.GetRequiredService(set.Type), seal))];
        RefuseTheSameName();
        foreach (SettingsSet set in given)
        {
            RememberOwner(set);
        }
    }

    public event Action? Changed;

    public IReadOnlyList<OwnSettings> All { get; }

    public OwnSettings? Of(Type owner)
    {
        return byOwner.GetValueOrDefault(owner);
    }

    public OwnSettings? Find(string name)
    {
        return All.FirstOrDefault((OwnSettings settings) => settings.Name == name);
    }

    public async Task LoadAsync(CancellationToken stop)
    {
        SavedSettings saved = await storage.ReadAsync<SavedSettings>(Name, stop) ?? [];
        foreach (OwnSettings settings in All)
        {
            IReadOnlyList<OwnSetting> misfits = settings.Open(saved.Of(settings));
            foreach (OwnSetting misfit in misfits)
            {
                log.LogWarning("What was saved for \"{Setting}\" does not fit any more, so the usual value counts.", misfit.Title);
            }
        }
    }

    public async Task SaveAsync(OwnSettings settings, IReadOnlyDictionary<string, JsonElement> right, CancellationToken stop)
    {
        settings.Use(right);
        await storage.ChangeAsync<SavedSettings>(Name, (SavedSettings? before) => (before ?? []).With(settings), stop);
        Changed?.Invoke();
    }

    private void RefuseTheSameName()
    {
        string? twice = SameName.FindIn(All.Select((OwnSettings settings) => settings.Name));
        if (twice is not null)
        {
            throw new InvalidOperationException($"Two classes keep their settings under the name \"{twice}\". Give one of them another name.");
        }
    }

    private void RememberOwner(SettingsSet set)
    {
        OwnSettings settings = All.First((OwnSettings known) => known.Type == set.Type);
        if (set.Owner is null || settings.Title is not null)
        {
            return;
        }

        if (!byOwner.TryAdd(set.Owner, settings))
        {
            throw new InvalidOperationException(
                $"{set.Owner.Name} asks for two classes with settings. Put them together, or give one a title with AddSettings.");
        }
    }
}
