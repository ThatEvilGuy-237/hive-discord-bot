using System.ComponentModel;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;
using Hive.Client;

namespace HiveBot.Tools;

public sealed class OwnTool
{
    private const string AsyncEnding = "Async";

    private readonly MethodInfo method;

    private OwnTool(ToolBox box, MethodInfo method, ToolAttribute attribute)
    {
        this.method = method;
        Box = box;
        Name = MakeName(method.Name);
        About = ReadAbout(method);
        ReadsOnly = attribute.ReadsOnly;
    }

    public ToolBox Box { get; }

    public string Name { get; }

    public string About { get; }

    public bool ReadsOnly { get; }

    public static IReadOnlyList<OwnTool> ReadAll(ToolBox box)
    {
        List<OwnTool> tools = [];
        foreach (MethodInfo method in box.Type.GetMethods(BindingFlags.Public | BindingFlags.Instance))
        {
            ToolAttribute? attribute = method.GetCustomAttribute<ToolAttribute>();
            if (attribute is not null)
            {
                tools.Add(new OwnTool(box, method, attribute));
            }
        }

        return tools.Count > 0 ? tools : throw new InvalidOperationException($"{box.Type.Name} has no public method with [Tool].");
    }

    public void GiveTo(HiveRun run, object owner)
    {
        IEnumerable<Type> parameters = method.GetParameters().Select((ParameterInfo parameter) => parameter.ParameterType);
        Type shape = Expression.GetDelegateType([.. parameters, method.ReturnType]);
        ToolEffect effect = ReadsOnly ? ToolEffect.ReadsOnly : ToolEffect.ChangesSomething;
        run.AddTool(Name, method.CreateDelegate(shape, owner), effect);
    }

    private static string MakeName(string method)
    {
        bool endsWithAsync = method.EndsWith(AsyncEnding, StringComparison.Ordinal);
        string name = endsWithAsync ? method[..^AsyncEnding.Length] : method;
        return JsonNamingPolicy.SnakeCaseLower.ConvertName(name);
    }

    private static string ReadAbout(MethodInfo method)
    {
        DescriptionAttribute? description = method.GetCustomAttribute<DescriptionAttribute>();
        if (description is null)
        {
            string name = $"{method.DeclaringType?.Name}.{method.Name}";
            throw new InvalidOperationException($"{name} needs a [Description(\"...\")]. The agent reads it to know what the tool is for.");
        }

        return description.Description;
    }
}
