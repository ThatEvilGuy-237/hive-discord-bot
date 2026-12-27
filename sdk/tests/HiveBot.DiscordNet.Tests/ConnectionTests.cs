using HiveBot.DiscordNet.Connection;
using HiveBot.DiscordNet.Servers;
using HiveBot.DiscordNet.Tests.Stage;

namespace HiveBot.DiscordNet.Tests;

public sealed class ConnectionTests
{
    [Fact]
    public async Task ItConnectsAndKnowsItsServers()
    {
        await using DiscordStage stage = await DiscordStage.StartAsync();
        ServerCard server = Assert.Single(stage.Get<ServerMap>().Read());
        Assert.Equal("The Night Shift", server.Name);
        Assert.Equal(["kitchen", "film-night", "planning"], server.Channels.Select((ChannelCard channel) => channel.Name));
        Assert.Equal(["Hanging out", "Hanging out", "Behind the scenes"], server.Channels.Select((ChannelCard channel) => channel.Group));
        Assert.Equal([true, true, false], server.Channels.Select((ChannelCard channel) => channel.IsOpen));
        Assert.All(server.Channels, (ChannelCard channel) => Assert.True(channel.MayRead && channel.MayWrite));
        Assert.Equal(["Hosts"], server.Roles.Select((RoleCard role) => role.Name));
    }

    [Fact]
    public async Task ItComesBackWhenTheLineBreaks()
    {
        await using DiscordStage stage = await DiscordStage.StartAsync();
        DiscordGateway line = stage.Gateway;
        List<DiscordStatus> seen = [];
        line.Changed += () => seen.Add(line.State.Status);
        stage.Town.Wire.Cut();
        await stage.UntilAsync(() => seen.Contains(DiscordStatus.Away));
        await stage.UntilAsync(() => line.State.Status == DiscordStatus.On);
        Assert.Null(line.State.Problem);
        await line.DisconnectAsync();
        Assert.Equal(DiscordStatus.Off, line.State.Status);
    }

    [Fact]
    public async Task ATokenIsCheckedBeforeItIsKept()
    {
        await using DiscordStage stage = await DiscordStage.StartAsync(false);
        TokenCheck check = stage.Get<TokenCheck>();
        BotCard card = await check.AskAsync(stage.Town.Token, CancellationToken.None);
        Assert.Equal(("Raven", true), (card.Name, card.ReadsMessages));
        Assert.Contains($"client_id={stage.Town.Bot.Id}", card.InviteLink);
        stage.Town.ReadsMessages = false;
        Assert.False((await check.AskAsync(stage.Town.Token, CancellationToken.None)).ReadsMessages);
        DiscordRefusedException refused = await Assert.ThrowsAsync<DiscordRefusedException>(() => check.AskAsync(stage.Town.Token.Replace("0001", "0002"), CancellationToken.None));
        Assert.Equal(DiscordTroubles.UnknownToken, refused.Message);
        refused = await Assert.ThrowsAsync<DiscordRefusedException>(() => check.AskAsync("nonsense", CancellationToken.None));
        Assert.Equal(DiscordTroubles.UnknownToken, refused.Message);
    }

    [Fact]
    public async Task WithoutTheRightToReadItSaysWhatToSwitchOn()
    {
        await using DiscordStage stage = await DiscordStage.StartAsync(false);
        stage.Town.Wire.RefusesWith = 4014;
        await stage.Gateway.ConnectAsync(stage.Town.Token);
        await stage.UntilAsync(() => stage.Gateway.State.Status == DiscordStatus.Refused);
        Assert.Equal(DiscordTroubles.MayNotRead, stage.Gateway.State.Problem);
        stage.Town.Wire.RefusesWith = null;
        await stage.ConnectAsync();
        Assert.Equal(DiscordStatus.On, stage.Gateway.State.Status);
    }

    [Fact]
    public async Task AWrongTokenEndsTheTrying()
    {
        await using DiscordStage stage = await DiscordStage.StartAsync(false);
        await stage.Gateway.ConnectAsync(stage.Town.Token.Replace("0001", "0002"));
        await stage.UntilAsync(() => stage.Gateway.State.Status == DiscordStatus.Refused);
        Assert.Equal(DiscordTroubles.UnknownToken, stage.Gateway.State.Problem);
    }
}
