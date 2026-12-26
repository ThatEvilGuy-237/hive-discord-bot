namespace HiveBot;

public sealed record CommandAnswer(string Text, bool IsOnlyForYou = false)
{
    public static CommandAnswer OnlyForYou(string text)
    {
        return new CommandAnswer(text, true);
    }
}
