using System.Text.RegularExpressions;

namespace HiveBot.Storage;

public sealed partial class PictureStore
{
    public const int BiggestPicture = 2_000_000;

    private static readonly byte[] PngBegins = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private readonly string folder;

    public PictureStore(string folder)
    {
        this.folder = folder;
        Directory.CreateDirectory(folder);
    }

    public async Task<byte[]?> ReadAsync(string name, CancellationToken stop)
    {
        string path = PathOf(name);
        return File.Exists(path) ? await File.ReadAllBytesAsync(path, stop) : null;
    }

    public long? ChangedAt(string name)
    {
        string path = PathOf(name);
        return File.Exists(path) ? new DateTimeOffset(File.GetLastWriteTimeUtc(path)).ToUnixTimeMilliseconds() : null;
    }

    public async Task SaveAsync(string name, byte[] picture, CancellationToken stop)
    {
        if (picture.Length > BiggestPicture || !picture.AsSpan().StartsWith(PngBegins))
        {
            throw new InvalidDataException("A picture is a PNG of at most 2 MB.");
        }

        string path = PathOf(name);
        await File.WriteAllBytesAsync(path + ".new", picture, stop);
        File.Move(path + ".new", path, true);
    }

    public void Remove(string name)
    {
        File.Delete(PathOf(name));
    }

    private string PathOf(string name)
    {
        if (!Allowed().IsMatch(name))
        {
            throw new ArgumentException($"\"{name}\" is no name for a picture. Use small letters, digits and dashes.", nameof(name));
        }

        return Path.Combine(folder, $"{name}.png");
    }

    [GeneratedRegex("^[a-z][a-z0-9-]{0,62}$", RegexOptions.CultureInvariant)]
    private static partial Regex Allowed();
}
