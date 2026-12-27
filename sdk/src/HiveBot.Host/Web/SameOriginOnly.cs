using HiveBot.Host.Panel;
using Microsoft.AspNetCore.Http;

namespace HiveBot.Host.Web;

public sealed class SameOriginOnly(RequestDelegate next)
{
    private const string SenderHeader = "Sec-Fetch-Site";
    private const string OwnPage = "same-origin";
    private const string TypedByHand = "none";

    public Task InvokeAsync(HttpContext http)
    {
        if (OnlyReads(http.Request) || IsSentByUs(http.Request))
        {
            return next(http);
        }

        http.Response.StatusCode = StatusCodes.Status403Forbidden;
        return http.Response.WriteAsJsonAsync(new ProblemCard("Another website sent this. Open the panel itself."));
    }

    private static bool OnlyReads(HttpRequest request)
    {
        return HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method);
    }

    private static bool IsSentByUs(HttpRequest request)
    {
        string? sender = request.Headers[SenderHeader];
        bool isNoBrowser = string.IsNullOrEmpty(sender);
        return isNoBrowser || sender == OwnPage || sender == TypedByHand;
    }
}
