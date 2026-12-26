using HiveBot.Host.Look;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Look;

[ApiController]
[Route("api/look")]
public sealed class LookController(LookBook look, AppIconBook icons) : ControllerBase
{
    private const int BiggestIcons = 2_000_000;

    [HttpGet]
    public LookView Show()
    {
        return new LookView(look.Now?.Design, look.Now?.Made, icons.DrawnFrom);
    }

    [HttpPut]
    public async Task<LookView> Save(SavedLook wish, CancellationToken stop)
    {
        await look.SaveAsync(wish, stop);
        return Show();
    }

    [HttpDelete]
    public async Task<LookView> Remove(CancellationToken stop)
    {
        await look.RemoveAsync(stop);
        return Show();
    }

    [HttpPut("icons")]
    [RequestSizeLimit(BiggestIcons)]
    public async Task<IActionResult> SaveIcons(AppIcons drawn, CancellationToken stop)
    {
        await icons.SaveAsync(drawn, stop);
        return NoContent();
    }
}
