using HiveBot.Host.Panel;
using Microsoft.AspNetCore.Http;

namespace HiveBot.Host.Web;

public sealed class OwnPagesOnly(RequestDelegate next)
{
    private const string SentBy = "Sec-Fetch-Site";

    public Task InvokeAsync(HttpContext http)
    {
        HttpRequest request = http.Request;
        bool changes = !HttpMethods.IsGet(request.Method) && !HttpMethods.IsHead(request.Method);
        string? sender = request.Headers[SentBy];
        if (!changes || string.IsNullOrEmpty(sender) || sender is "same-origin" or "none")
        {
            return next(http);
        }

        http.Response.StatusCode = StatusCodes.Status403Forbidden;
        return http.Response.WriteAsJsonAsync(new ProblemCard("Another website sent this. Open the panel itself."));
    }
}
