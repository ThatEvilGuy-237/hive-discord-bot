using System.Security.Cryptography;
using System.Text;
using Discord;
using Discord.WebSocket;
using HiveBot.Commands;
using HiveBot.DiscordNet.Lines;
using HiveBot.DiscordNet.Listening;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Speaking;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HiveBot.DiscordNet.Hands;

public sealed class SlashCommands : IOnDiscord
{
    private const string Sent = "commands-sent";
    private const int LongestAnswer = 2000;

    private static readonly TimeSpan AtOnce = TimeSpan.FromSeconds(1.5);

    private readonly SemaphoreSlim sending = new SemaphoreSlim(1, 1);
    private readonly CommandBook commands;
    private readonly CommandRuleBook rules;
    private readonly BotShelf shelf;
    private readonly ILogger<SlashCommands> log;

    private DiscordSocketClient? current;

    public SlashCommands(CommandBook commands, CommandRuleBook rules, [FromKeyedServices(CoreServices.Engine)] BotShelf shelf, ILogger<SlashCommands> log)
    {
        this.commands = commands;
        this.rules = rules;
        this.shelf = shelf;
        this.log = log;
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

    private void SendAgain()
    {
        if (current is { LoginState: LoginState.LoggedIn } client)
        {
            _ = Task.Run(() => SendAsync(client));
        }
    }

    private async Task SendAsync(DiscordSocketClient client)
    {
        await sending.WaitAsync();
        try
        {
            IReadOnlyList<OwnCommand> on = commands.On;
            string mark = $"{client.CurrentUser.Id} {MarkOf(on)}";
            if (await shelf.ReadAsync<string>(Sent) == mark)
            {
                return;
            }

            await client.BulkOverwriteGlobalApplicationCommandsAsync([.. on.Select(Describe)]);
            await shelf.WriteAsync(Sent, mark);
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

    private bool IsForCaretakers(OwnCommand command)
    {
        return rules.Of(command).Who == WhoMayUse.Caretakers;
    }

    private string MarkOf(IReadOnlyList<OwnCommand> all)
    {
        StringBuilder text = new StringBuilder();
        foreach (OwnCommand command in all)
        {
            text.Append(command.Name).Append('|').Append(command.About).Append('|').Append(IsForCaretakers(command)).Append('\n');
            foreach (OwnOption option in command.Options)
            {
                text.Append(option.Name).Append('|').Append(option.About).Append('|').Append(option.Kind).Append('|').Append(option.IsNeeded).Append('|').AppendJoin(',', option.Choices).Append('\n');
            }
        }

        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text.ToString())));
    }

    private ApplicationCommandProperties Describe(OwnCommand command)
    {
        SlashCommandBuilder builder = new SlashCommandBuilder();
        builder.WithName(command.Name).WithDescription(command.About);
        if (IsForCaretakers(command))
        {
            builder.WithDefaultMemberPermissions(GuildPermission.ManageGuild);
        }

        foreach (OwnOption option in command.Options.OrderByDescending((OwnOption one) => one.IsNeeded))
        {
            SlashCommandOptionBuilder one = new SlashCommandOptionBuilder();
            one.WithName(option.Name).WithDescription(option.About).WithRequired(option.IsNeeded).WithType(TypeOf(option.Kind));
            foreach (string choice in option.Choices)
            {
                one.AddChoice(choice, choice);
            }

            builder.AddOption(one);
        }

        return builder.Build();
    }

    private static ApplicationCommandOptionType TypeOf(OptionKind kind)
    {
        return kind switch
        {
            OptionKind.WholeNumber => ApplicationCommandOptionType.Integer,
            OptionKind.Number => ApplicationCommandOptionType.Number,
            OptionKind.YesOrNo => ApplicationCommandOptionType.Boolean,
            OptionKind.Person => ApplicationCommandOptionType.User,
            _ => ApplicationCommandOptionType.String,
        };
    }

    private async Task AnswerAsync(SocketSlashCommand call, DiscordSocketClient client)
    {
        try
        {
            IChannel channel = (IChannel?)call.Channel ?? await call.GetChannelAsync();
            Dictionary<string, object> given = call.Data.Options.ToDictionary(
                (SocketSlashCommandDataOption one) => one.Name,
                (SocketSlashCommandDataOption one) => one.Value is IUser user ? PersonMaker.Of(user) : one.Value);
            Task<CommandAnswer> work = commands.RunAsync(call.CommandName, given, PersonMaker.CallerOf(call.User), PlaceMaker.Of(channel, call.User, client), CancellationToken.None);
            bool isOnlyForYou = commands.Find(call.CommandName)?.IsOnlyForYou ?? true;
            bool isLate = await Task.WhenAny(work, Task.Delay(AtOnce)) != work;
            if (isLate)
            {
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

    private static async Task SayAsync(SocketSlashCommand call, CommandAnswer answer, bool isLate)
    {
        bool isFirst = !isLate;
        foreach (string part in LongText.Split(answer.Text, LongestAnswer))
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
}
