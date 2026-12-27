using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Discord;
using HiveBot.Commands;

namespace HiveBot.DiscordNet.Interactions;

public sealed class CommandList(CommandRegistry commands, CommandRuleStore rules)
{
    public IReadOnlyList<SlashCommandProperties> Read()
    {
        return [.. commands.On.Select(Describe)];
    }

    public string MakeFingerprint()
    {
        string everything = JsonSerializer.Serialize(commands.On.Select(DescribeInWords));
        byte[] fingerprint = SHA256.HashData(Encoding.UTF8.GetBytes(everything));
        return Convert.ToHexString(fingerprint);
    }

    private static SlashCommandOptionBuilder Describe(OptionInfo option)
    {
        SlashCommandOptionBuilder builder = new SlashCommandOptionBuilder();
        builder.WithName(option.Name).WithDescription(option.About).WithRequired(option.IsNeeded).WithType(TypeOf(option.Kind));
        foreach (string choice in option.Choices)
        {
            builder.AddChoice(choice, choice);
        }

        return builder;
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

    private static string DescribeInWords(OptionInfo option)
    {
        return $"{option.Name}|{option.About}|{option.Kind}|{option.IsNeeded}|{string.Join(',', option.Choices)}";
    }

    private SlashCommandProperties Describe(CommandInfo command)
    {
        SlashCommandBuilder builder = new SlashCommandBuilder();
        builder.WithName(command.Name).WithDescription(command.About);
        if (IsForCaretakers(command))
        {
            builder.WithDefaultMemberPermissions(GuildPermission.ManageGuild);
        }

        foreach (OptionInfo option in command.Options.OrderByDescending((OptionInfo option) => option.IsNeeded))
        {
            builder.AddOption(Describe(option));
        }

        return builder.Build();
    }

    private string DescribeInWords(CommandInfo command)
    {
        IEnumerable<string> options = command.Options.Select(DescribeInWords);
        return $"{command.Name}|{command.About}|{IsForCaretakers(command)}|{string.Join('/', options)}";
    }

    private bool IsForCaretakers(CommandInfo command)
    {
        return rules.Of(command).Who == WhoMayUse.Caretakers;
    }
}
