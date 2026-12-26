using System.Text.RegularExpressions;
using HiveBot.Host.Panel;

namespace HiveBot.Host.Look;

public sealed partial class LookBook(BotShelf shelf, PictureBook icons)
{
    private const string Name = "look";
    private const string DrawnFrom = "app-icons";
    private const int MostTokens = 120;

    private static readonly string[] IconNames = ["icon-192", "icon-512", "maskable-512", "apple-touch-icon"];

    public event Action? Changed;

    public SavedLook? Now { get; private set; }

    public string? IconsFrom { get; private set; }

    public string Styles => Now is null ? string.Empty : $":root:root{{color-scheme:{Now.Design.Mode};{string.Concat(Now.Tokens.Select((KeyValuePair<string, string> one) => $"{one.Key}:{one.Value};"))}}}";

    public async Task OpenAsync(CancellationToken stop)
    {
        Now = await shelf.ReadAsync<SavedLook>(Name, stop);
        IconsFrom = await shelf.ReadAsync<string>(DrawnFrom, stop);
    }

    public async Task SaveAsync(SavedLook look, CancellationToken stop)
    {
        if (!IsRight(look))
        {
            throw new PanelRefusedException("The panel cannot wear this. Choose another design.");
        }

        await shelf.WriteAsync(Name, look, stop);
        Now = look;
        Changed?.Invoke();
    }

    public async Task RemoveAsync(CancellationToken stop)
    {
        await shelf.RemoveAsync(Name, stop);
        Now = null;
        Changed?.Invoke();
    }

    public async Task SaveIconsAsync(AppIcons drawn, CancellationToken stop)
    {
        if (!Stamp().IsMatch(drawn.From) || drawn.Pictures.Keys.Except(IconNames).Any())
        {
            throw new PanelRefusedException("These are not the icons of the panel.");
        }

        foreach (KeyValuePair<string, byte[]> one in drawn.Pictures)
        {
            await icons.SaveAsync(one.Key, one.Value, stop);
        }

        await shelf.WriteAsync(DrawnFrom, drawn.From, stop);
        IconsFrom = drawn.From;
    }

    public Task<byte[]?> ReadIconAsync(string name, CancellationToken stop)
    {
        return IconNames.Contains(name) ? icons.ReadAsync(name, stop) : Task.FromResult<byte[]?>(null);
    }

    public string Paint(string text)
    {
        return ColourPlace().Replace(text, (Match place) =>
        {
            string? own = Now?.Tokens.GetValueOrDefault(place.Groups[1].Value);
            return own is not null && Colour().IsMatch(own) ? own : place.Groups[2].Value;
        });
    }

    private static bool IsRight(SavedLook look)
    {
        Design design = look.Design;
        bool isDesign = design.Mode is "dark" or "light" && Colour().IsMatch(design.Accent) && Colour().IsMatch(design.Surface) && Words().IsMatch(design.Font);
        return isDesign && look.Tokens.Count is > 0 and <= MostTokens
            && look.Tokens.All((KeyValuePair<string, string> one) => TokenName().IsMatch(one.Key) && Words().IsMatch(one.Value) && !one.Value.Contains("url(", StringComparison.OrdinalIgnoreCase));
    }

    [GeneratedRegex("^#[0-9a-f]{6}(?:[0-9a-f]{2})?$", RegexOptions.CultureInvariant)]
    private static partial Regex Colour();

    [GeneratedRegex("^[a-z0-9]{1,20}$", RegexOptions.CultureInvariant)]
    private static partial Regex Stamp();

    [GeneratedRegex("^--[a-z0-9-]{1,40}$", RegexOptions.CultureInvariant)]
    private static partial Regex TokenName();

    [GeneratedRegex("^[A-Za-z0-9#%(),.'\" -]{1,300}$", RegexOptions.CultureInvariant)]
    private static partial Regex Words();

    [GeneratedRegex(@"var\((--color-[a-z0-9-]+)(?:\s*,\s*([^()]*))?\)", RegexOptions.CultureInvariant)]
    private static partial Regex ColourPlace();
}
