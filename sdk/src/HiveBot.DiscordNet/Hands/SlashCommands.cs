using System.Security.Cryptography;
using System.Text;
using Discord;
using Discord.Net;
using Discord.WebSocket;
using HiveBot.Commands;
using HiveBot.DiscordNet.Lines;
using HiveBot.DiscordNet.Listening;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Speaking;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HiveBot.DiscordNet.Hands;

public sealed class SlashCommands(CommandBook commands, [FromKeyedServices(CoreServices.Engine)] BotShelf shelf, ILogger<SlashCommands> log) : IOnDiscord
{
    private const string Sent = "commands-sent";
    private const int LongestAnswer = 2000;

    private static readonly TimeSpan AtOnce = TimeSpan.FromSeconds(1.5);

    public void Attach(DiscordSocketClient client)
    {
        client.SlashCommandExecuted += (SocketSlashCommand call) =>
        {
            _ = Task.Run(() => AnswerAsync(call, client));
            return Task.CompletedTask;
        };
    }

    public async Task BeginAsync(DiscordSocketClient client)
    {
        string mark = $"{client.CurrentUser.Id} {MarkOf(commands.All)}";
        if (await shelf.ReadAsync<string>(Sent) == mark)
        {
            return;
        }

        try
        {
            await client.BulkOverwriteGlobalApplicationCommandsAsync([.. commands.All.Select(Describe)]);
            await shelf.WriteAsync(Sent, mark);
        }
        catch (HttpException refused)
        {
            log.LogWarning(refused, "Discord did not take the commands.");
        }
    }

    private static string MarkOf(IReadOnlyList<OwnCommand> all)
    {
        StringBuilder text = new StringBuilder();
        foreach (OwnCommand command in all)
        {
            text.Append(command.Name).Append('|').Append(command.About).Append('\n');
            foreach (OwnOption option in command.Options)
            {
                text.Append(option.Name).Append('|').Append(option.About).Append('|').Append(option.Kind).Append('|').Append(option.IsNeeded).Append('|').AppendJoin(',', option.Choices).Append('\n');
            }
        }

        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text.ToString())));
    }

    private static ApplicationCommandProperties Describe(OwnCommand command)
    {
        SlashCommandBuilder builder = new SlashCommandBuilder();
        builder.WithName(command.Name).WithDescription(command.About);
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
            Talk talk = new Talk(PersonMaker.Of(call.User), PlaceMaker.Of(channel, call.User, client));
            Dictionary<string, object> given = call.Data.Options.ToDictionary(
                (SocketSlashCommandDataOption one) => one.Name,
                (SocketSlashCommandDataOption one) => one.Value is IUser user ? PersonMaker.Of(user) : one.Value);
            Task<CommandAnswer> work = commands.RunAsync(call.CommandName, given, talk, CancellationToken.None);
            bool isOnlyForYou = commands.All.FirstOrDefault((OwnCommand one) => one.Name == call.CommandName)?.IsOnlyForYou ?? true;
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
