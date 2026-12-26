using Microsoft.Extensions.Configuration;

namespace HiveBot.Host;

public sealed record HostSettings(string Http, string Data, string Panel, string? Site, Uri? DiscordApi, string? DiscordLive)
{
    private const string UsualDoor = "http://127.0.0.1:8223";

    public static HostSettings Read(IConfiguration given, string home)
    {
        string data = given["Data"] ?? Path.Combine(home, "data");
        string panel = given["Panel"] ?? Path.Combine(AppContext.BaseDirectory, "wwwroot");
        Uri? discord = given["DiscordApi"] is string api ? new Uri(api) : null;
        return new HostSettings(given["Http"] ?? UsualDoor, Path.GetFullPath(data), Path.GetFullPath(panel), given["Site"]?.TrimEnd('/'), discord, given["DiscordLive"]);
    }

    public void OpenDataFolder()
    {
        if (OperatingSystem.IsWindows())
        {
            Directory.CreateDirectory(Data);
            return;
        }

        Directory.CreateDirectory(Data, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }
}
