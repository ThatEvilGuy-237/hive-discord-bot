namespace HiveBot.Settings;

public interface ISeal
{
    string Close(string secret);

    string? Open(string? closed);
}
