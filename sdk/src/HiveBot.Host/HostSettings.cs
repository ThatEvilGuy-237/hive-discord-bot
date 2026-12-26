using Microsoft.Extensions.Configuration;

namespace HiveBot.Host;

public sealed record HostSettings(string Http, string Data, string Panel)
{
    private const string UsualAddress = "http://127.0.0.1:8223";
    private const UnixFileMode OnlyForUs = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute;

    public string? Site { get; init; }

    public Uri? DiscordApi { get; init; }

    public string? DiscordLive { get; init; }

    public static HostSettings Read(IConfiguration given, string home)
    {
        string http = given["Http"] ?? UsualAddress;
        string data = given["Data"] ?? Path.Combine(home, "data");
        string panel = given["Panel"] ?? Path.Combine(AppContext.BaseDirectory, "wwwroot");
        string? api = given["DiscordApi"];
        HostSettings settings = new HostSettings(http, Path.GetFullPath(data), Path.GetFullPath(panel));
        return settings with
        {
            Site = given["Site"]?.TrimEnd('/'),
            DiscordApi = api is null ? null : new Uri(api),
            DiscordLive = given["DiscordLive"],
        };
    }

    public void OpenDataFolder()
    {
        if (OperatingSystem.IsWindows())
        {
            Directory.CreateDirectory(Data);
            return;
        }

        Directory.CreateDirectory(Data, OnlyForUs);
    }
}
