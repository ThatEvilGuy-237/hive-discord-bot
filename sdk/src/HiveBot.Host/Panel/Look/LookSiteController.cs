using System.Net.Mime;
using HiveBot.Host.Look;
using HiveBot.Host.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Look;

[AllowAnonymous]
[ApiController]
public sealed class LookSiteController(LookPainter painter, AppIconStore icons, HostSettings settings) : ControllerBase
{
    private const string IconsFolder = "icons";

    [HttpGet("/design.css")]
    public ContentResult Styles()
    {
        Response.Headers.CacheControl = Caching.AskEveryTime;
        return Content(painter.WriteStyles(), MediaTypeNames.Text.Css);
    }

    [HttpGet("/manifest.webmanifest")]
    public Task<IActionResult> Manifest(CancellationToken stop)
    {
        string path = Path.Combine(settings.Panel, "manifest.webmanifest");
        return PaintFileAsync(path, MediaTypeNames.Application.Manifest, stop);
    }

    [HttpGet("/icons/icon.svg")]
    public Task<IActionResult> Mark(CancellationToken stop)
    {
        string path = Path.Combine(settings.Panel, IconsFolder, "icon.svg");
        return PaintFileAsync(path, MediaTypeNames.Image.Svg, stop);
    }

    [HttpGet("/icons/{name:regex(^[[a-z0-9-]]+$)}.png")]
    public async Task<IActionResult> Icon(string name, CancellationToken stop)
    {
        Response.Headers.CacheControl = Caching.AskEveryTime;
        string own = Path.Combine(settings.Panel, IconsFolder, $"{name}.png");
        if (System.IO.File.Exists(own))
        {
            return PhysicalFile(own, MediaTypeNames.Image.Png);
        }

        byte[]? drawn = await icons.ReadAsync(name, stop);
        return drawn is null ? NotFound() : File(drawn, MediaTypeNames.Image.Png);
    }

    private async Task<IActionResult> PaintFileAsync(string path, string kind, CancellationToken stop)
    {
        Response.Headers.CacheControl = Caching.AskEveryTime;
        if (!System.IO.File.Exists(path))
        {
            return NotFound();
        }

        string text = await System.IO.File.ReadAllTextAsync(path, stop);
        return Content(painter.Paint(text), kind);
    }
}
