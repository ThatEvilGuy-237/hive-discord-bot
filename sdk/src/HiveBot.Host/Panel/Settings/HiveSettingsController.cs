using HiveBot.Host.Connections;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Settings;

[ApiController]
[Route("api/settings/hive")]
public sealed class HiveSettingsController(SettingsViews views, HiveConnection hive) : ControllerBase
{
    [HttpPut]
    public async Task<SettingsView> Use(HiveBody body, CancellationToken stop)
    {
        await hive.UseAsync(body.Address, body.Key, stop);
        return await views.ReadAsync(stop);
    }

    [HttpDelete]
    public async Task<SettingsView> Leave(CancellationToken stop)
    {
        await hive.LeaveAsync(stop);
        return await views.ReadAsync(stop);
    }
}
