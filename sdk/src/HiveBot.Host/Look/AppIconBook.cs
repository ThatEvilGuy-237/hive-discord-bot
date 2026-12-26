using System.Text.RegularExpressions;
using HiveBot.Host.Panel;

namespace HiveBot.Host.Look;

public sealed partial class AppIconBook(EngineShelf shelf, HostSettings settings) : IBook
{
    private const string Name = "app-icons";

    private static readonly string[] IconNames = ["icon-192", "icon-512", "maskable-512", "apple-touch-icon"];

    private readonly PictureBook pictures = new PictureBook(Path.Combine(settings.Data, Name));

    public string? DrawnFrom { get; private set; }

    public async Task OpenAsync(CancellationToken stop)
    {
        DrawnFrom = await shelf.ReadAsync<string>(Name, stop);
    }

    public async Task SaveAsync(AppIcons drawn, CancellationToken stop)
    {
        bool hasStrangeNames = drawn.Pictures.Keys.Except(IconNames).Any();
        if (hasStrangeNames || !Stamp().IsMatch(drawn.From))
        {
            throw new PanelRefusedException("These are not the icons of the panel.");
        }

        foreach ((string name, byte[] picture) in drawn.Pictures)
        {
            await pictures.SaveAsync(name, picture, stop);
        }

        await shelf.WriteAsync(Name, drawn.From, stop);
        DrawnFrom = drawn.From;
    }

    public async Task<byte[]?> ReadAsync(string name, CancellationToken stop)
    {
        return IconNames.Contains(name) ? await pictures.ReadAsync(name, stop) : null;
    }

    [GeneratedRegex("^[a-z0-9]{1,20}$", RegexOptions.CultureInvariant)]
    private static partial Regex Stamp();
}
