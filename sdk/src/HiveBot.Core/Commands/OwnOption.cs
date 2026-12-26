using System.ComponentModel;
using System.Reflection;

namespace HiveBot.Commands;

public sealed class OwnOption
{
    private readonly ParameterInfo parameter;

    public OwnOption(ParameterInfo parameter)
    {
        this.parameter = parameter;
        Type type = Nullable.GetUnderlyingType(parameter.ParameterType) ?? parameter.ParameterType;
        Name = NameOf(parameter.Name ?? string.Empty);
        About = parameter.GetCustomAttribute<DescriptionAttribute>()?.Description ?? Name;
        IsNeeded = !parameter.HasDefaultValue;
        Choices = type.IsEnum ? [.. Enum.GetNames(type)] : [];
        Kind = KindOf(type);
    }

    public string Name { get; }

    public string About { get; }

    public OptionKind Kind { get; }

    public bool IsNeeded { get; }

    public IReadOnlyList<string> Choices { get; }

    public string? Usual => parameter is { HasDefaultValue: true, DefaultValue: object usual } ? Convert.ToString(usual, System.Globalization.CultureInfo.InvariantCulture) : null;

    public object? Read(object? given)
    {
        if (given is null)
        {
            return IsNeeded ? throw new CommandRefusedException($"It still needs \"{Name}\".") : parameter.DefaultValue;
        }

        Type type = Nullable.GetUnderlyingType(parameter.ParameterType) ?? parameter.ParameterType;
        if (type.IsInstanceOfType(given))
        {
            return given;
        }

        try
        {
            return type.IsEnum ? Enum.Parse(type, given.ToString()!, true) : Convert.ChangeType(given, type, System.Globalization.CultureInfo.InvariantCulture);
        }
        catch (Exception wrong) when (wrong is FormatException or InvalidCastException or OverflowException or ArgumentException)
        {
            throw new CommandRefusedException($"\"{given}\" does not fit \"{Name}\".");
        }
    }

    private static OptionKind KindOf(Type type)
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

        return type == typeof(Person)
            ? OptionKind.Person
            : throw new InvalidOperationException($"A command cannot ask for a {type.Name}. Use text, a number, yes or no, a Person or an enum.");
    }

    private static string NameOf(string name)
    {
        return string.Concat(name.Select((char letter, int at) => char.IsUpper(letter) && at > 0 ? $"-{char.ToLowerInvariant(letter)}" : char.ToLowerInvariant(letter).ToString()));
    }
}
