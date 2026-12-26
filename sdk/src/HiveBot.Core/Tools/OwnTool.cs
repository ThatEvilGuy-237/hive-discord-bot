using System.ComponentModel;
using System.Linq.Expressions;
using System.Reflection;
using Hive.Client;

namespace HiveBot.Tools;

public sealed class OwnTool
{
    private const string Async = "Async";

    private readonly MethodInfo method;

    private OwnTool(ToolBox box, MethodInfo method, ToolAttribute mark)
    {
        this.method = method;
        Box = box;
        Name = NameOf(method.Name);
        About = method.GetCustomAttribute<DescriptionAttribute>()?.Description
            ?? throw new InvalidOperationException($"{box.Type.Name}.{method.Name} needs a [Description(\"...\")]. The agent reads it to know what the tool is for.");
        ReadsOnly = mark.ReadsOnly;
    }

    public ToolBox Box { get; }

    public string Name { get; }

    public string About { get; }

    public bool ReadsOnly { get; }

    public static IReadOnlyList<OwnTool> In(ToolBox box)
    {
        List<OwnTool> tools = [];
        foreach (MethodInfo method in box.Type.GetMethods(BindingFlags.Public | BindingFlags.Instance))
        {
            if (method.GetCustomAttribute<ToolAttribute>() is ToolAttribute mark)
            {
                tools.Add(new OwnTool(box, method, mark));
            }
        }

        return tools.Count > 0 ? tools : throw new InvalidOperationException($"{box.Type.Name} has no public method with [Tool].");
    }

    public void GiveTo(HiveRun run, object owner)
    {
        Type[] shape = [.. method.GetParameters().Select((ParameterInfo parameter) => parameter.ParameterType), method.ReturnType];
        run.AddTool(Name, method.CreateDelegate(Expression.GetDelegateType(shape), owner), ReadsOnly ? ToolEffect.ReadsOnly : ToolEffect.ChangesSomething);
    }

    private static string NameOf(string method)
    {
        string name = method.EndsWith(Async, StringComparison.Ordinal) ? method[..^Async.Length] : method;
        return string.Concat(name.Select((char letter, int at) => char.IsUpper(letter) && at > 0 ? $"_{char.ToLowerInvariant(letter)}" : char.ToLowerInvariant(letter).ToString()));
    }
}
