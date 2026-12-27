using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Text.Json;

namespace HiveBot.Commands;

public sealed class OptionInfo
{
    private readonly Type type;
    private readonly object? usual;

    public OptionInfo(ParameterInfo parameter)
    {
        type = Nullable.GetUnderlyingType(parameter.ParameterType) ?? parameter.ParameterType;
        usual = parameter.HasDefaultValue ? parameter.DefaultValue : null;
        Name = JsonNamingPolicy.KebabCaseLower.ConvertName(parameter.Name ?? string.Empty);
        About = parameter.GetCustomAttribute<DescriptionAttribute>()?.Description ?? Name;
        IsNeeded = !parameter.HasDefaultValue;
        Choices = type.IsEnum ? [.. Enum.GetNames(type)] : [];
        Kind = FindKind(type);
    }

    public string Name { get; }

    public string About { get; }

    public OptionKind Kind { get; }

    public bool IsNeeded { get; }

    public IReadOnlyList<string> Choices { get; }

    public string? Usual => usual is null ? null : Convert.ToString(usual, CultureInfo.InvariantCulture);

    public object? Read(object? given)
    {
        if (given is null)
        {
            return IsNeeded ? throw new CommandRefusedException($"It still needs \"{Name}\".") : usual;
        }

        if (type.IsInstanceOfType(given))
        {
            return given;
        }

        try
        {
            return Change(given);
        }
        catch (Exception misfit) when (misfit is FormatException or InvalidCastException or OverflowException or ArgumentException)
        {
            throw new CommandRefusedException($"\"{given}\" does not fit \"{Name}\".");
        }
    }

    private static OptionKind FindKind(Type type)
    {
        if (type == typeof(string) || type.IsEnum)
        {
            return OptionKind.Text;
        }

        if (type == typeof(int) || type == typeof(long))
        {
            return OptionKind.WholeNumber;
        }

        if (type == typeof(double) || type == typeof(decimal))
        {
            return OptionKind.Number;
        }

        if (type == typeof(bool))
        {
            return OptionKind.YesOrNo;
        }

        if (type == typeof(Person))
        {
            return OptionKind.Person;
        }

        throw new InvalidOperationException($"A command cannot ask for a {type.Name}. Use text, a number, yes or no, a Person or an enum.");
    }

    private object Change(object given)
    {
        if (type.IsEnum)
        {
            return Enum.Parse(type, given.ToString()!, true);
        }

        return Convert.ChangeType(given, type, CultureInfo.InvariantCulture);
    }
}
