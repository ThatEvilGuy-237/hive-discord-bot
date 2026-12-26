using System.Reflection;
using System.Text.RegularExpressions;

namespace HiveBot.Commands;

public sealed partial class OwnCommand
{
    private const int LongestAbout = 100;

    private readonly MethodInfo method;

    private OwnCommand(CommandSet set, MethodInfo method, CommandAttribute mark)
    {
        this.method = method;
        Type = set.Type;
        IsAlwaysThere = set.IsAlwaysThere;
        Name = Allowed().IsMatch(mark.Name)
            ? mark.Name
            : throw new InvalidOperationException($"\"{mark.Name}\" cannot be a command. Use 1 to 32 small letters, digits and dashes.");
        About = mark.About.Length is > 0 and <= LongestAbout
            ? mark.About
            : throw new InvalidOperationException($"Say what /{Name} does in 1 to {LongestAbout} characters.");
        IsOnlyForYou = mark.OnlyForYou;
        Who = mark.Who;
        Options = [.. method.GetParameters().Where((ParameterInfo one) => one.ParameterType != typeof(CancellationToken)).Select((ParameterInfo one) => new OwnOption(one))];
    }

    public Type Type { get; }

    public string Name { get; }

    public string About { get; }

    public bool IsOnlyForYou { get; }

    public bool IsAlwaysThere { get; }

    public WhoMayUse Who { get; }

    public IReadOnlyList<OwnOption> Options { get; }

    public static IReadOnlyList<OwnCommand> In(CommandSet set)
    {
        List<OwnCommand> commands = [];
        foreach (MethodInfo method in set.Type.GetMethods(BindingFlags.Public | BindingFlags.Instance))
        {
            if (method.GetCustomAttribute<CommandAttribute>() is CommandAttribute mark)
            {
                commands.Add(new OwnCommand(set, method, mark));
            }
        }

        return commands.Count > 0 ? commands : throw new InvalidOperationException($"{set.Type.Name} has no public method with [Command].");
    }

    public async Task<CommandAnswer> RunAsync(object owner, IReadOnlyDictionary<string, object> given, CancellationToken stop)
    {
        Queue<OwnOption> options = new Queue<OwnOption>(Options);
        object?[] values = [.. method.GetParameters().Select((ParameterInfo one) => one.ParameterType == typeof(CancellationToken) ? stop : ValueOf(options.Dequeue(), given))];
        object? result;
        try
        {
            result = method.Invoke(owner, values);
        }
        catch (TargetInvocationException wrapped) when (wrapped.InnerException is Exception problem)
        {
            throw problem;
        }

        return result switch
        {
            Task<string> text => new CommandAnswer(await text, IsOnlyForYou),
            Task<CommandAnswer> answer => await answer,
            CommandAnswer answer => answer,
            string text => new CommandAnswer(text, IsOnlyForYou),
            _ => throw new InvalidOperationException($"/{Name} has to give back a text or a CommandAnswer."),
        };
    }

    private static object? ValueOf(OwnOption option, IReadOnlyDictionary<string, object> given)
    {
        return option.Read(given.GetValueOrDefault(option.Name));
    }

    [GeneratedRegex("^[a-z0-9-]{1,32}$", RegexOptions.CultureInvariant)]
    private static partial Regex Allowed();
}
