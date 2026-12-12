namespace ECommerce.UseCases.Common.Models;

public sealed record EmailOtpPayload(
    string CodeHash,
    int FailedAttempts,
    DateTimeOffset LastOtpSendTime);