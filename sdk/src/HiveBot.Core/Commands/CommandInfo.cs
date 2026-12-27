using System.Reflection;
using System.Text.RegularExpressions;

namespace HiveBot.Commands;

public sealed partial class CommandInfo
{
    private readonly MethodInfo method;
    private readonly IReadOnlyList<ParameterInfo> parameters;

    private CommandInfo(CommandSet set, MethodInfo method, CommandAttribute attribute)
    {
        this.method = method;
        parameters = method.GetParameters();
        Type = set.Type;
        IsAlwaysThere = set.IsAlwaysThere;
        Name = CheckName(attribute.Name);
        About = CheckAbout(attribute);
        IsOnlyForYou = attribute.OnlyForYou;
        Who = attribute.Who;
        Options = [.. parameters.Where(IsOption).Select((ParameterInfo parameter) => new OptionInfo(parameter))];
    }

    public Type Type { get; }

    public string Name { get; }

    public string About { get; }

    public bool IsOnlyForYou { get; }

    public bool IsAlwaysThere { get; }

    public WhoMayUse Who { get; }

    public IReadOnlyList<OptionInfo> Options { get; }

    public static IReadOnlyList<CommandInfo> ReadAll(CommandSet set)
    {
        List<CommandInfo> commands = [];
        foreach (MethodInfo method in set.Type.GetMethods(BindingFlags.Public | BindingFlags.Instance))
        {
            CommandAttribute? attribute = method.GetCustomAttribute<CommandAttribute>();
            if (attribute is not null)
            {
                commands.Add(new CommandInfo(set, method, attribute));
            }
        }

        return commands.Count > 0 ? commands : throw new InvalidOperationException($"{set.Type.Name} has no public method with [Command].");
    }

    public async Task<CommandAnswer> RunAsync(object owner, IReadOnlyDictionary<string, object> given, CancellationToken stop)
    {
        object?[] values = ReadValues(given, stop);
        object? result = method.Invoke(owner, BindingFlags.DoNotWrapExceptions, null, values, null);
        return result switch
        {
            string text => new CommandAnswer(text, IsOnlyForYou),
            Task<string> text => new CommandAnswer(await text, IsOnlyForYou),
            CommandAnswer answer => answer,
            Task<CommandAnswer> answer => await answer,
            _ => throw new InvalidOperationException($"/{Name} has to give back a text or a CommandAnswer."),
        };
    }

    private static bool IsOption(ParameterInfo parameter)
    {
        return parameter.ParameterType != typeof(CancellationToken);
    }

    private static string CheckName(string name)
    {
        if (!Allowed().IsMatch(name))
        {
            throw new InvalidOperationException($"\"{name}\" cannot be a command. Use 1 to 32 small letters, digits and dashes.");
        }

        return name;
    }

    private static string CheckAbout(CommandAttribute attribute)
    {
        if (attribute.About.Length is 0 or > DiscordLimits.CommandAbout)
        {
            throw new InvalidOperationException($"Say what /{attribute.Name} does in 1 to {DiscordLimits.CommandAbout} characters.");
        }

        return attribute.About;
    }

    private object?[] ReadValues(IReadOnlyDictionary<string, object> given, CancellationToken stop)
    {
        Queue<OptionInfo> options = new Queue<OptionInfo>(Options);
        List<object?> values = [];
        foreach (ParameterInfo parameter in parameters)
        {
            if (!IsOption(parameter))
            {
                values.Add(stop);
                continue;
            }

            OptionInfo option = options.Dequeue();
            values.Add(option.Read(given.GetValueOrDefault(option.Name)));
        }

        return [.. values];
    }

    [GeneratedRegex("^[a-z0-9-]{1,32}$", RegexOptions.CultureInvariant)]
    private static partial Regex Allowed();
}
