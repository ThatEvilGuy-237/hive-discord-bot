using System.Security.Cryptography;
using HiveBot.Settings;
using Microsoft.AspNetCore.DataProtection;

namespace HiveBot.Host.Settings;

public sealed class SecretBox(IDataProtectionProvider protection) : ISeal
{
    private readonly IDataProtector lid = protection.CreateProtector("HiveBot.Secrets");

    public string Close(string secret)
    {
        return lid.Protect(secret);
    }

    public string? Open(string? closed)
    {
        if (closed is null)
        {
            return null;
        }

        try
        {
            return lid.Unprotect(closed);
        }
        catch (CryptographicException)
        {
            return null;
        }
    }
}
