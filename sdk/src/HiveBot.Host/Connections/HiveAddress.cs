using HiveBot.Host.Panel;

namespace HiveBot.Host.Connections;

public static class HiveAddress
{
    private const string Door = "/api";

    public static Uri Read(string? typed)
    {
        string text = (typed ?? string.Empty).Trim().TrimEnd('/');
        if (!text.Contains("://", StringComparison.Ordinal))
        {
            text = (text.StartsWith("localhost", StringComparison.OrdinalIgnoreCase) || text.StartsWith("127.0.0.1", StringComparison.Ordinal) ? "http://" : "https://") + text;
        }

        if (!Uri.TryCreate(text, UriKind.Absolute, out Uri? address) || address.Host.Length == 0)
        {
            throw new PanelRefusedException("This is no address of a Hive. It looks like https://hive.example.");
        }

        return address.AbsolutePath.EndsWith(Door, StringComparison.Ordinal) ? address : new Uri(address, Door);
    }
}
