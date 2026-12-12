using ECommerce.UseCases.Common.Models;

namespace ECommerce.UseCases.Common.Interfaces;

public interface IEmailOtpStore
{
    Task SaveAsync(string email, EmailOtpPayload payload, CancellationToken ct = default);
    Task<(EmailOtpPayload Payload, bool IsValid)?> ValidateAndConsumeAsync(string email, string code, CancellationToken ct = default);
    Task RemoveAsync(string email, CancellationToken ct = default);
    Task<EmailOtpPayload?> GetAsync(string email, CancellationToken ct = default);

    Task<bool> IsLockedOutAsync(string email, CancellationToken ct = default);
    Task SetLockoutAsync(string email, CancellationToken ct = default);

}
