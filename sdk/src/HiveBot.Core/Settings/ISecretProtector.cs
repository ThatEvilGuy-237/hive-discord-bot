namespace HiveBot.Settings;

public interface ISecretProtector
{
    string Protect(string secret);

    string? Unprotect(string? closed);
}
