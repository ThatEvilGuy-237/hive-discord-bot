using Discord;

namespace HiveBot.DiscordNet.Connection;

public sealed record BotCard(string Id, string Name, string PictureUrl, bool ReadsMessages)
{
    private const ApplicationFlags MayRead = ApplicationFlags.GatewayMessageContent | ApplicationFlags.GatewayMessageContentLimited;
    private const ushort PictureSize = 128;

    private static readonly GuildPermissions Needed = new GuildPermissions(
        viewChannel: true, sendMessages: true, sendMessagesInThreads: true, readMessageHistory: true, embedLinks: true, manageWebhooks: true);

    public string InviteLink => $"https://discord.com/oauth2/authorize?client_id={Id}&scope=bot+applications.commands&permissions={Needed.RawValue}";

    public string SettingsLink => $"https://discord.com/developers/applications/{Id}/bot";

    public static BotCard Of(ISelfUser user, IApplication application)
    {
        string picture = user.GetAvatarUrl(ImageFormat.Png, PictureSize) ?? user.GetDefaultAvatarUrl();
        return new BotCard(application.Id.ToString(), user.Username, picture, (application.Flags & MayRead) != 0);
    }
}
