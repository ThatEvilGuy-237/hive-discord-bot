using Microsoft.AspNetCore.Http;

namespace HiveBot.Host.Web;

internal static class BodyReader
{
    public static async Task<byte[]> ReadBytesAsync(this HttpRequest request, CancellationToken stop)
    {
        using MemoryStream bytes = new MemoryStream();
        await request.Body.CopyToAsync(bytes, stop);
        return bytes.ToArray();
    }
}
