using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;

namespace HiveBot.Host.Web;

internal static class PanelSite
{
    private const string FirstPage = "index.html";
    private const string NamedByContent = "/assets";
    private const string NotBuilt = "The panel is not built yet. Run \"npm ci\" and \"npm run build\" in the folder panel, and start the bot again.";

    private static readonly string ContentPolicy = string.Join(
        "; ",
        "default-src 'none'",
        "script-src 'self'",
        "style-src 'self'",
        "img-src 'self' data: blob: https://cdn.discordapp.com",
        "font-src 'self'",
        "connect-src 'self'",
        "manifest-src 'self'",
        "worker-src 'self'",
        "form-action 'self'",
        "base-uri 'none'",
        "frame-ancestors 'none'");

    public static void ServePanel(this WebApplication app, string folder)
    {
        bool isBuilt = File.Exists(Path.Combine(folder, FirstPage));
        if (!isBuilt)
        {
            app.MapWhen(IsForThePanel, (IApplicationBuilder site) => site.Run(SayItIsNotBuiltAsync));
            return;
        }

        PhysicalFileProvider files = new PhysicalFileProvider(folder);
        StaticFileOptions options = new StaticFileOptions();
        options.FileProvider = files;
        options.OnPrepareResponse = SetCaching;
        app.MapWhen(IsForThePanel, (IApplicationBuilder site) =>
        {
            site.UseStaticFiles(options);
            site.Run((HttpContext http) => SendFirstPageAsync(http, files));
        });
    }

    public static Task AddHeadersAsync(HttpContext http, RequestDelegate next)
    {
        IHeaderDictionary headers = http.Response.Headers;
        headers.ContentSecurityPolicy = ContentPolicy;
        headers.XContentTypeOptions = "nosniff";
        headers["Referrer-Policy"] = "no-referrer";
        headers["Permissions-Policy"] = "camera=(), geolocation=(), microphone=(), payment=()";
        if (http.Request.IsHttps)
        {
            headers["Cross-Origin-Opener-Policy"] = "same-origin";
        }

        return next(http);
    }

    private static bool IsForThePanel(HttpContext http)
    {
        return http.GetEndpoint() is null && !http.Request.Path.StartsWithSegments("/api");
    }

    private static Task SayItIsNotBuiltAsync(HttpContext http)
    {
        return http.Response.WriteAsync(NotBuilt);
    }

    private static void SetCaching(StaticFileResponseContext file)
    {
        bool isNamedByContent = file.Context.Request.Path.StartsWithSegments(NamedByContent);
        file.Context.Response.Headers.CacheControl = isNamedByContent ? Caching.Forever : Caching.AskEveryTime;
    }

    private static async Task SendFirstPageAsync(HttpContext http, PhysicalFileProvider files)
    {
        if (!AsksForAPage(http.Request))
        {
            http.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        http.Response.ContentType = "text/html; charset=utf-8";
        http.Response.Headers.CacheControl = Caching.AskEveryTime;
        await http.Response.SendFileAsync(files.GetFileInfo(FirstPage), http.RequestAborted);
    }

    private static bool AsksForAPage(HttpRequest request)
    {
        bool onlyReads = HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method);
        return onlyReads && !Path.HasExtension(request.Path);
    }
}
