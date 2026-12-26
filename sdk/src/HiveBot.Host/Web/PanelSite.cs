using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;

namespace HiveBot.Host.Web;

internal static class PanelSite
{
    private const string FirstPage = "index.html";
    private const string NamedByContent = "/assets";
    private const string KeepForever = "public, max-age=31536000, immutable";
    private const string AskEveryTime = "no-cache";
    private const string NotBuilt = "The panel is not built yet. Run \"npm ci\" and \"npm run build\" in the folder panel, and start the bot again.";
    private const string OnlyOwnParts =
        "default-src 'none'; script-src 'self'; style-src 'self'; img-src 'self' data: blob: https://cdn.discordapp.com; font-src 'self'; connect-src 'self'; "
        + "manifest-src 'self'; worker-src 'self'; form-action 'self'; base-uri 'none'; frame-ancestors 'none'";

    public static void ServePanel(this WebApplication app, string folder)
    {
        if (!File.Exists(Path.Combine(folder, FirstPage)))
        {
            app.MapWhen(IsForThePanel, (IApplicationBuilder site) => site.Run((HttpContext http) => http.Response.WriteAsync(NotBuilt)));
            return;
        }

        PhysicalFileProvider files = new PhysicalFileProvider(folder);
        StaticFileOptions options = new StaticFileOptions();
        options.FileProvider = files;
        options.OnPrepareResponse = SetKeeping;
        app.MapWhen(IsForThePanel, (IApplicationBuilder site) =>
        {
            site.UseStaticFiles(options);
            site.Run((HttpContext http) => SendFirstPageAsync(http, files));
        });
    }

    public static Task AddHeadersAsync(HttpContext http, RequestDelegate next)
    {
        IHeaderDictionary headers = http.Response.Headers;
        headers.ContentSecurityPolicy = OnlyOwnParts;
        headers.XContentTypeOptions = "nosniff";
        headers["Referrer-Policy"] = "no-referrer";
        if (http.Request.IsHttps)
        {
            headers["Cross-Origin-Opener-Policy"] = "same-origin";
        }

        headers["Permissions-Policy"] = "camera=(), geolocation=(), microphone=(), payment=()";
        return next(http);
    }

    private static bool IsForThePanel(HttpContext http)
    {
        return http.GetEndpoint() is null && !http.Request.Path.StartsWithSegments("/api");
    }

    private static void SetKeeping(StaticFileResponseContext context)
    {
        context.Context.Response.Headers.CacheControl = context.Context.Request.Path.StartsWithSegments(NamedByContent) ? KeepForever : AskEveryTime;
    }

    private static async Task SendFirstPageAsync(HttpContext http, PhysicalFileProvider files)
    {
        bool reads = HttpMethods.IsGet(http.Request.Method) || HttpMethods.IsHead(http.Request.Method);
        if (!reads || Path.HasExtension(http.Request.Path))
        {
            http.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        http.Response.ContentType = "text/html; charset=utf-8";
        http.Response.Headers.CacheControl = AskEveryTime;
        await http.Response.SendFileAsync(files.GetFileInfo(FirstPage), http.RequestAborted);
    }
}
