using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Security;

public sealed class OtpProtectionSettingsValidator : IValidateOptions<OtpProtectionSettings>
{
    public ValidateOptionsResult Validate(string? name, OtpProtectionSettings options)
    {
        if (string.IsNullOrWhiteSpace(options.HmacKeyBase64))
            return ValidateOptionsResult.Fail("OtpProtection:HmacKeyBase64 is required.");

        byte[] key;

        try
        {
            key = Convert.FromBase64String(options.HmacKeyBase64);
        }
        catch (FormatException)
        {
            return ValidateOptionsResult.Fail("OtpProtection:HmacKeyBase64 must be a valid Base64 value.");
        }

        if (key.Length < 32)
            return ValidateOptionsResult.Fail("OTP HMAC key must decode to at least 32 bytes.");

        return ValidateOptionsResult.Success;
    }
}