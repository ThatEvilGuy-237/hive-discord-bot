using System.Text;
using System.Text.RegularExpressions;
using HiveBot.Texts;

namespace HiveBot.Host.Look;

public sealed partial class LookPainter(LookStore looks)
{
    public string WriteStyles()
    {
        SavedLook? look = looks.Now;
        if (look is null)
        {
            return string.Empty;
        }

        StringBuilder styles = new StringBuilder($":root:root{{color-scheme:{look.Design.Mode.ToWord()};");
        foreach ((string name, string value) in look.Tokens)
        {
            styles.Append($"{name}:{value};");
        }

        return styles.Append('}').ToString();
    }

    public string Paint(string text)
    {
        return ColourPlace().Replace(text, PaintPlace);
    }

    private string PaintPlace(Match place)
    {
        string token = place.Groups["token"].Value;
        string usual = place.Groups["usual"].Value;
        return looks.Now?.ColourOf(token) ?? usual;
    }

    [GeneratedRegex(@"var\((?<token>--color-[a-z0-9-]+)(?:\s*,\s*(?<usual>[^()]*))?\)", RegexOptions.CultureInvariant)]
    private static partial Regex ColourPlace();
}
