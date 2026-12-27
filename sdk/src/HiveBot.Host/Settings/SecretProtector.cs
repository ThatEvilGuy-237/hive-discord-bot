using System.Security.Cryptography;
using HiveBot.Settings;
using Microsoft.AspNetCore.DataProtection;

namespace HiveBot.Host.Settings;

public sealed class SecretProtector(IDataProtectionProvider protection) : ISecretProtector
{
    private readonly IDataProtector protector = protection.CreateProtector("HiveBot.Secrets");

    public string Protect(string secret)
    {
        return protector.Protect(secret);
    }

    public string? Unprotect(string? closed)
    {
        if (closed is null)
        {
            return null;
        }

        try
        {
            return protector.Unprotect(closed);
        }
        catch (CryptographicException)
        {
            return null;
        }
    }
}
