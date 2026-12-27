using System.Collections.Concurrent;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace HiveBot;

public partial class BotStorage
{
    internal static readonly JsonSerializerOptions Json = CreateJson();

    private readonly ConcurrentDictionary<string, SemaphoreSlim> gates = new ConcurrentDictionary<string, SemaphoreSlim>();
    private readonly string folder;

    public BotStorage(string folder)
    {
        this.folder = folder;
        Directory.CreateDirectory(folder);
    }

    public Task<T?> ReadAsync<T>(string name, CancellationToken stop = default) where T : class
    {
        return LockedAsync(name, () => LoadAsync<T>(name, stop), stop);
    }

    public Task WriteAsync<T>(string name, T value, CancellationToken stop = default) where T : class
    {
        return ChangeAsync<T>(name, (T? _) => value, stop);
    }

    public Task<T> ChangeAsync<T>(string name, Func<T?, T> change, CancellationToken stop = default) where T : class
    {
        return LockedAsync(name, async () =>
        {
            T changed = change(await LoadAsync<T>(name, stop));
            await StoreAsync(name, changed, stop);
            return changed;
        }, stop);
    }

    public Task RemoveAsync(string name, CancellationToken stop = default)
    {
        return LockedAsync(name, () =>
        {
            File.Delete(PathOf(name));
            return Task.FromResult(true);
        }, stop);
    }

    public async Task<IReadOnlyList<T>> ListAsync<T>(string name, CancellationToken stop = default)
    {
        return await ReadAsync<List<T>>(name, stop) ?? [];
    }

    public Task AddAsync<T>(string name, T thing, CancellationToken stop = default)
    {
        return ChangeAsync<List<T>>(name, (List<T>? known) => [.. known ?? [], thing], stop);
    }

    private static JsonSerializerOptions CreateJson()
    {
        JsonSerializerOptions options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.WriteIndented = true;
        options.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
        options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.KebabCaseLower, false));
        return options;
    }

    private async Task<TResult> LockedAsync<TResult>(string name, Func<Task<TResult>> work, CancellationToken stop)
    {
        if (!Allowed().IsMatch(name))
        {
            throw new ArgumentException($"\"{name}\" is no name for something in the storage. Use small letters, digits and dashes.", nameof(name));
        }

        SemaphoreSlim gate = gates.GetOrAdd(name, (string _) => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(stop);
        try
        {
            return await work();
        }
        finally
        {
            gate.Release();
        }
    }

    private async Task<T?> LoadAsync<T>(string name, CancellationToken stop) where T : class
    {
        string path = PathOf(name);
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            await using FileStream file = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<T>(file, Json, stop);
        }
        catch (JsonException broken)
        {
            throw new InvalidDataException($"{path} is no longer readable. Repair it, or move it away to begin without it.", broken);
        }
    }

    private async Task StoreAsync<T>(string name, T value, CancellationToken stop)
    {
        string path = PathOf(name);
        string fresh = path + ".new";
        FileStreamOptions options = new FileStreamOptions();
        options.Mode = FileMode.Create;
        options.Access = FileAccess.Write;
        if (!OperatingSystem.IsWindows())
        {
            options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
        }

        await using (FileStream file = new FileStream(fresh, options))
        {
            await JsonSerializer.SerializeAsync(file, value, Json, stop);
            file.Flush(true);
        }

        File.Move(fresh, path, true);
    }

    private string PathOf(string name)
    {
        return Path.Combine(folder, name + ".json");
    }

    [GeneratedRegex("^[a-z0-9][a-z0-9-]{0,63}$", RegexOptions.CultureInvariant)]
    private static partial Regex Allowed();
}
