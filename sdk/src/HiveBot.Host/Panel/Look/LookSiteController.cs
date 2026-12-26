using HiveBot.Host.Look;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Look;

[AllowAnonymous]
[ApiController]
public sealed class LookSiteController(LookBook book, HostSettings host) : ControllerBase
{
    private const string Icons = "icons";
    private const string Png = "image/png";
    private const string AskEveryTime = "no-cache";

    [HttpGet("/design.css")]
    public ContentResult Styles()
    {
        Response.Headers.CacheControl = AskEveryTime;
        return Content(book.Styles, "text/css");
    }

    [HttpGet("/manifest.webmanifest")]
    public Task<IActionResult> Manifest(CancellationToken stop)
    {
        return PaintedAsync("manifest.webmanifest", "application/manifest+json", stop);
    }

    [HttpGet("/icons/icon.svg")]
    public Task<IActionResult> Mark(CancellationToken stop)
    {
        return PaintedAsync(Path.Combine(Icons, "icon.svg"), "image/svg+xml", stop);
    }

    [HttpGet("/icons/{name:regex(^[[a-z0-9-]]+$)}.png")]
    public async Task<IActionResult> Icon(string name, CancellationToken stop)
    {
        Response.Headers.CacheControl = AskEveryTime;
        string own = Path.Combine(host.Panel, Icons, name + ".png");
        if (System.IO.File.Exists(own))
        {
            return PhysicalFile(own, Png);
        }

        return await book.ReadIconAsync(name, stop) is byte[] drawn ? File(drawn, Png) : NotFound();
    }

    private async Task<IActionResult> PaintedAsync(string name, string kind, CancellationToken stop)
    {
        Response.Headers.CacheControl = AskEveryTime;
        string path = Path.Combine(host.Panel, name);
        return System.IO.File.Exists(path) ? Content(book.Paint(await System.IO.File.ReadAllTextAsync(path, stop)), kind) : NotFound();
    }
}
