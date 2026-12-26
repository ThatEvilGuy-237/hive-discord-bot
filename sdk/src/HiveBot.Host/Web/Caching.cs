namespace HiveBot.Host.Web;

internal static class Caching
{
    public const string Forever = "public, max-age=31536000, immutable";
    public const string AskEveryTime = "no-cache";
}
