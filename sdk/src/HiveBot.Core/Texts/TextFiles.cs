using System.Collections.Concurrent;

namespace HiveBot.Texts;

public static class TextFiles
{
    private static readonly ConcurrentDictionary<TextFile, string> Known = new ConcurrentDictionary<TextFile, string>();

    public static string Read(TextFile file)
    {
        return Known.GetOrAdd(file, Load);
    }

    private static string Load(TextFile file)
    {
        string name = file.ToWord();
        using Stream? content = typeof(TextFiles).Assembly.GetManifestResourceStream(name);
        if (content is null)
        {
            throw new InvalidOperationException($"There is no text called \"{name}\".");
        }

        using StreamReader reader = new StreamReader(content);
        return reader.ReadToEnd().Trim();
    }
}
