namespace ECommerce.Infrastructure.Security;
public sealed class OtpProtectionSettings
{
    public const string SectionName = "OtpProtection";

    public string HmacKeyBase64 { get; set; } = string.Empty;
}

