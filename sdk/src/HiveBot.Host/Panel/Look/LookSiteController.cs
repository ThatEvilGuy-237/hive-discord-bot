using System.Net.Mime;
using HiveBot.Host.Look;
using HiveBot.Host.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Look;

[AllowAnonymous]
[ApiController]
public sealed class LookSiteController(LookBook book, HostSettings host) : ControllerBase
{
    private const string Icons = "icons";

    [HttpGet("/design.css")]
    public ContentResult Styles()
    {
        Response.Headers.CacheControl = Caching.AskEveryTime;
        return Content(book.Styles, MediaTypeNames.Text.Css);
    }

    [HttpGet("/manifest.webmanifest")]
    public Task<IActionResult> Manifest(CancellationToken stop)
    {
        return PaintedAsync("manifest.webmanifest", MediaTypeNames.Application.Manifest, stop);
    }

    [HttpGet("/icons/icon.svg")]
    public Task<IActionResult> Mark(CancellationToken stop)
    {
        return PaintedAsync(Path.Combine(Icons, "icon.svg"), MediaTypeNames.Image.Svg, stop);
    }

    [HttpGet("/icons/{name:regex(^[[a-z0-9-]]+$)}.png")]
    public async Task<IActionResult> Icon(string name, CancellationToken stop)
    {
        Response.Headers.CacheControl = Caching.AskEveryTime;
        string own = Path.Combine(host.Panel, Icons, name + ".png");
        if (System.IO.File.Exists(own))
        {
            return PhysicalFile(own, MediaTypeNames.Image.Png);
        }

        return await book.ReadIconAsync(name, stop) is byte[] drawn ? File(drawn, MediaTypeNames.Image.Png) : NotFound();
    }

    private async Task<IActionResult> PaintedAsync(string name, string kind, CancellationToken stop)
    {
        Response.Headers.CacheControl = Caching.AskEveryTime;
        string path = Path.Combine(host.Panel, name);
        return System.IO.File.Exists(path) ? Content(book.Paint(await System.IO.File.ReadAllTextAsync(path, stop)), kind) : NotFound();
    }
}
