using System.Text.Json;

namespace HiveBot.Texts;

public static class EnumWord
{
    public static string ToWord(this Enum value)
    {
        return JsonNamingPolicy.KebabCaseLower.ConvertName(value.ToString());
    }
}
