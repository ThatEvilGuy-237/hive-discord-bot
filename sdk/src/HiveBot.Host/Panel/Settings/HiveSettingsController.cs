using HiveBot.Host.Connections;
using Microsoft.AspNetCore.Mvc;

namespace HiveBot.Host.Panel.Settings;

[ApiController]
[Route("api/settings/hive")]
public sealed class HiveSettingsController(SettingsViewMaker views, HiveConnection hive) : ControllerBase
{
    [HttpPut]
    public async Task<SettingsView> Use(HiveBody body, CancellationToken stop)
    {
        await hive.ConnectAsync(body.Address, body.Key, stop);
        return await views.ReadAsync(stop);
    }

    [HttpDelete]
    public async Task<SettingsView> Leave(CancellationToken stop)
    {
        await hive.DisconnectAsync(stop);
        return await views.ReadAsync(stop);
    }
}
