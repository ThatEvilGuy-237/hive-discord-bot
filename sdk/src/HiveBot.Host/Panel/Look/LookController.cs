using HiveBot.Host.Look;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Look;

[ApiController]
[Route("api/look")]
public sealed class LookController(LookBook book) : ControllerBase
{
    private const int BiggestIcons = 2_000_000;

    [HttpGet]
    public LookView Show()
    {
        return new LookView(book.Now?.Design, book.Now?.Made, book.IconsFrom);
    }

    [HttpPut]
    public async Task<LookView> Save(SavedLook look, CancellationToken stop)
    {
        await book.SaveAsync(look, stop);
        return Show();
    }

    [HttpDelete]
    public async Task<LookView> Remove(CancellationToken stop)
    {
        await book.RemoveAsync(stop);
        return Show();
    }

    [HttpPut("icons")]
    [RequestSizeLimit(BiggestIcons)]
    public async Task<IActionResult> SaveIcons(AppIcons drawn, CancellationToken stop)
    {
        await book.SaveIconsAsync(drawn, stop);
        return NoContent();
    }
}
