using Discord;
using Discord.WebSocket;
using HiveBot.Commands;
using HiveBot.Context;
using HiveBot.DiscordNet.Connection;
using HiveBot.DiscordNet.Messages;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Speaking;
using HiveBot.Storage;
using Microsoft.Extensions.Logging;

namespace HiveBot.DiscordNet.Interactions;

public sealed class SlashCommandHandler : IDiscordHandler
{
    private const string SentName = "commands-sent";

    private static readonly TimeSpan SaysItThinksAfter = TimeSpan.FromSeconds(1.5);

    private readonly SemaphoreSlim sending = new SemaphoreSlim(1, 1);
    private readonly CommandRegistry commands;
    private readonly CommandList list;
    private readonly EngineStorage storage;
    private readonly ILogger<SlashCommandHandler> log;

    private DiscordSocketClient? current;

    public SlashCommandHandler(CommandRegistry commands, CommandRuleStore rules, EngineStorage storage, ILogger<SlashCommandHandler> log)
    {
        this.commands = commands;
        this.storage = storage;
        this.log = log;
        list = new CommandList(commands, rules);
        rules.Changed += SendAgain;
    }

    public void Attach(DiscordSocketClient client)
    {
        client.SlashCommandExecuted += (SocketSlashCommand call) =>
        {
            _ = Task.Run(() => AnswerAsync(call, client));
            return Task.CompletedTask;
        };
    }

    public Task BeginAsync(DiscordSocketClient client)
    {
        current = client;
        return SendAsync(client);
    }

    private static Dictionary<string, object> ReadOptions(SocketSlashCommand call)
    {
        Dictionary<string, object> given = [];
        foreach (SocketSlashCommandDataOption option in call.Data.Options)
        {
            given[option.Name] = option.Value is IUser user ? PersonMaker.Of(user) : option.Value;
        }

        return given;
    }

    private static async Task SayAsync(SocketSlashCommand call, CommandAnswer answer, bool isLate)
    {
        bool isFirst = !isLate;
        foreach (string part in LongText.Split(answer.Text, DiscordLimits.Message))
        {
            if (isFirst)
            {
                await call.RespondAsync(part, ephemeral: answer.IsOnlyForYou, allowedMentions: AllowedMentions.None);
            }
            else
            {
                await call.FollowupAsync(part, ephemeral: answer.IsOnlyForYou, allowedMentions: AllowedMentions.None);
            }

            isFirst = false;
        }
    }

    private void SendAgain()
    {
        DiscordSocketClient? client = current;
        if (client is not null && client.LoginState == LoginState.LoggedIn)
        {
            _ = Task.Run(() => SendAsync(client));
        }
    }

    private async Task SendAsync(DiscordSocketClient client)
    {
        await sending.WaitAsync();
        try
        {
            await SendWhatChangedAsync(client);
        }
        catch (Exception refused)
        {
            log.LogWarning(refused, "Discord did not take the commands. The bot tries it again when it connects.");
        }
        finally
        {
            sending.Release();
        }
    }

    private async Task SendWhatChangedAsync(DiscordSocketClient client)
    {
        string fingerprint = $"{client.CurrentUser.Id} {list.MakeFingerprint()}";
        string? sent = await storage.ReadAsync<string>(SentName);
        if (sent == fingerprint)
        {
            return;
        }

        await client.BulkOverwriteGlobalApplicationCommandsAsync([.. list.Read()]);
        await storage.WriteAsync(SentName, fingerprint);
    }

    private async Task AnswerAsync(SocketSlashCommand call, DiscordSocketClient client)
    {
        try
        {
            Task<CommandAnswer> work = RunAsync(call, client);
            bool isLate = await Task.WhenAny(work, Task.Delay(SaysItThinksAfter)) != work;
            if (isLate)
            {
                bool isOnlyForYou = commands.Find(call.CommandName)?.IsOnlyForYou ?? true;
                await call.DeferAsync(isOnlyForYou);
            }

            CommandAnswer answer = await work;
            await SayAsync(call, answer, isLate);
        }
        catch (Exception problem)
        {
            log.LogError(problem, "/{Command} got lost.", call.CommandName);
        }
    }

    private async Task<CommandAnswer> RunAsync(SocketSlashCommand call, DiscordSocketClient client)
    {
        IChannel channel = call.Channel ?? await call.GetChannelAsync();
        Place place = PlaceMaker.Of(channel, call.User, client);
        Caller caller = PersonMaker.CallerOf(call.User);
        return await commands.RunAsync(call.CommandName, ReadOptions(call), caller, place, CancellationToken.None);
    }
}
