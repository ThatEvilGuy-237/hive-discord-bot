namespace HiveBot.DiscordNet.Rooms;

public sealed record ButtonName(ButtonKind Kind, Guid Question, int Number = 0)
{
    private const string Ours = "hive";
    private const char Between = ':';

    public static ButtonName? Read(string text)
    {
        string[] parts = text.Split(Between);
        if (parts.Length != 4 || parts[0] != Ours)
        {
            return null;
        }

        bool hasKind = Enum.TryParse(parts[1], out ButtonKind kind);
        bool hasNumber = int.TryParse(parts[2], out int number);
        bool hasQuestion = Guid.TryParseExact(parts[3], "N", out Guid question);
        return hasKind && hasNumber && hasQuestion ? new ButtonName(kind, question, number) : null;
    }

    public override string ToString()
    {
        return string.Join(Between, Ours, Kind, Number, Question.ToString("N"));
    }
}
