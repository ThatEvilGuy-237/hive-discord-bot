using HiveBot.Questions;

namespace HiveBot.DiscordNet.Rooms;

public static class ButtonNames
{
    public const string Yes = "yes";
    public const string No = "no";
    public const string Pick = "pick";
    public const string Say = "say";
    public const string Words = "words";

    private const string Ours = "hive";

    public static string Of(string what, OpenQuestion question, int number = 0)
    {
        return $"{Ours}:{what}:{number}:{question.Id:N}";
    }

    public static (string What, int Number, Guid Question)? Read(string name)
    {
        string[] parts = name.Split(':');
        bool isOurs = parts.Length == 4 && parts[0] == Ours;
        return isOurs && int.TryParse(parts[2], out int number) && Guid.TryParseExact(parts[3], "N", out Guid question) ? (parts[1], number, question) : null;
    }
}
