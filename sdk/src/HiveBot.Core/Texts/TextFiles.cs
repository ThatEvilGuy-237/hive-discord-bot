using System.Collections.Concurrent;

namespace HiveBot.Texts;

public static class TextFiles
{
    private static readonly ConcurrentDictionary<string, string> Known = new ConcurrentDictionary<string, string>();

    public static string Read(string name)
    {
        return Known.GetOrAdd(name, Load);
    }

    private static string Load(string name)
    {
        using Stream? file = typeof(TextFiles).Assembly.GetManifestResourceStream(name);
        if (file is null)
        {
            throw new InvalidOperationException($"There is no text called \"{name}\".");
        }

        using StreamReader reader = new StreamReader(file);
        return reader.ReadToEnd().Trim();
    }
}
