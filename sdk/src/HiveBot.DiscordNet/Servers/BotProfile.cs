using Discord;
using Discord.Net;
using HiveBot.DiscordNet.Connection;

namespace HiveBot.DiscordNet.Servers;

public sealed class BotProfile(DiscordGateway gateway)
{
    public Task ChangeNameAsync(string name)
    {
        return ChangeAsync((SelfUserProperties change) => change.Username = name);
    }

    public async Task ChangePictureAsync(byte[] picture)
    {
        using MemoryStream file = new MemoryStream(picture);
        await ChangeAsync((SelfUserProperties change) => change.Avatar = new Image(file));
    }

    private async Task ChangeAsync(Action<SelfUserProperties> change)
    {
        if (gateway.Client is null)
        {
            throw new DiscordRefusedException("The bot is not connected to Discord.");
        }

        try
        {
            await gateway.Client.CurrentUser.ModifyAsync(change);
        }
        catch (HttpException refused)
        {
            throw new DiscordRefusedException(DiscordTroubles.Describe(refused), refused);
        }
    }
}
