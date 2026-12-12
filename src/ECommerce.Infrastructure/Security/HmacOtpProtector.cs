using ECommerce.UseCases.Common.Interfaces;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace ECommerce.Infrastructure.Security;

public sealed class HmacOtpProtector : IOtpProtector
{
    private readonly byte[] _key;

    public HmacOtpProtector(IOptions<OtpProtectionSettings> options)
    {
        _key = Convert.FromBase64String(options.Value.HmacKeyBase64);

        if (_key.Length < 32)
        {
            throw new InvalidOperationException("The OTP HMAC key must be at least 32 bytes.");
        }
    }

    public string Protect(
        string purpose,
        string email,
        string code)
    {
        var data = BuildData(purpose, email, code);
        var hash = HMACSHA256.HashData(_key, data);

        return Convert.ToBase64String(hash);
    }

    public bool Verify(
        string purpose,
        string email,
        string code,
        string protectedCode)
    {
        byte[] expectedHash;

        try
        {
            expectedHash = Convert.FromBase64String(protectedCode);
        }
        catch (FormatException)
        {
            return false;
        }

        if (expectedHash.Length != 32)
            return false;

        var actualHash = HMACSHA256.HashData(
            _key,
            BuildData(purpose, email, code));

        return CryptographicOperations.FixedTimeEquals(
            actualHash,
            expectedHash);
    }

    private static byte[] BuildData(
        string purpose,
        string email,
        string code)
    {
        var normalizedPurpose = purpose.Trim().ToLowerInvariant();
        var normalizedEmail = email.Trim().ToLowerInvariant();

        var value = $"{normalizedPurpose}\n{normalizedEmail}\n{code}";

        return Encoding.UTF8.GetBytes(value);
    }
}
