using System.Text.RegularExpressions;

namespace HiveBot.DiscordNet.Rooms;

public sealed partial class FaceBook
{
    private const int BiggestPicture = 2_000_000;

    private static readonly byte[] PngBegins = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private readonly string folder;

    public FaceBook(string folder)
    {
        this.folder = folder;
        Directory.CreateDirectory(folder);
    }

    public async Task<byte[]?> ReadAsync(string agent, CancellationToken stop)
    {
        string path = PathOf(agent);
        return File.Exists(path) ? await File.ReadAllBytesAsync(path, stop) : null;
    }

    public long? ChangedAt(string agent)
    {
        string path = PathOf(agent);
        return File.Exists(path) ? new DateTimeOffset(File.GetLastWriteTimeUtc(path)).ToUnixTimeMilliseconds() : null;
    }

    public async Task SaveAsync(string agent, byte[] picture, CancellationToken stop)
    {
        if (picture.Length > BiggestPicture || !picture.AsSpan().StartsWith(PngBegins))
        {
            throw new InvalidDataException("A picture is a PNG of at most 2 MB.");
        }

        string path = PathOf(agent);
        await File.WriteAllBytesAsync(path + ".new", picture, stop);
        File.Move(path + ".new", path, true);
    }

    public void Remove(string agent)
    {
        File.Delete(PathOf(agent));
    }

    private string PathOf(string agent)
    {
        return Allowed().IsMatch(agent) ? Path.Combine(folder, agent + ".png") : throw new ArgumentException("This is no short name of an agent.", nameof(agent));
    }

    [GeneratedRegex("^[a-z][a-z0-9-]{0,62}$", RegexOptions.CultureInvariant)]
    private static partial Regex Allowed();
}
