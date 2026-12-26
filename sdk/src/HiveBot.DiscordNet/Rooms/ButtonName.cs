namespace HiveBot.DiscordNet.Rooms;

public sealed record ButtonName(ButtonKind Kind, Guid Question, int Number = 0)
{
    private const string Ours = "hive";

    public static ButtonName? Read(string text)
    {
        string[] parts = text.Split(':');
        if (parts.Length != 4 || parts[0] != Ours || !Enum.TryParse(parts[1], out ButtonKind kind))
        {
            return null;
        }

        bool isWhole = int.TryParse(parts[2], out int number) & Guid.TryParseExact(parts[3], "N", out Guid question);
        return isWhole ? new ButtonName(kind, question, number) : null;
    }

    public override string ToString()
    {
        return $"{Ours}:{Kind}:{Number}:{Question:N}";
    }
}
