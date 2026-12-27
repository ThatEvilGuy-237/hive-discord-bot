using HiveBot.Host.Look;
using HiveBot.Storage;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Look;

[ApiController]
[Route("api/look")]
public sealed class LookController(LookStore look, AppIconStore icons) : ControllerBase
{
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
    [RequestSizeLimit(PictureStore.BiggestPicture)]
    public async Task<IActionResult> SaveIcons(AppIcons drawn, CancellationToken stop)
    {
        await icons.SaveAsync(drawn, stop);
        return NoContent();
    }
}
