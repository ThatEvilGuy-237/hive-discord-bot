using HiveBot.Host.Panel;

namespace HiveBot.Host.Connections;

public static class HiveAddress
{
    private const string ApiPath = "/api";

    private static readonly string[] OwnMachine = ["localhost", "127.0.0.1"];

    public static Uri Read(string? typed)
    {
        string text = AddScheme((typed ?? string.Empty).Trim().TrimEnd('/'));
        bool isAddress = Uri.TryCreate(text, UriKind.Absolute, out Uri? address) && address.Host.Length > 0;
        if (!isAddress)
        {
            throw new PanelRefusedException("This is no address of a Hive. It looks like https://hive.example.");
        }

        return address!.AbsolutePath.EndsWith(ApiPath, StringComparison.Ordinal) ? address : new Uri(address, ApiPath);
    }

    private static string AddScheme(string text)
    {
        if (text.Contains("://", StringComparison.Ordinal))
        {
            return text;
        }

        bool isOwnMachine = OwnMachine.Any((string name) => text.StartsWith(name, StringComparison.OrdinalIgnoreCase));
        return isOwnMachine ? $"http://{text}" : $"https://{text}";
    }
}
