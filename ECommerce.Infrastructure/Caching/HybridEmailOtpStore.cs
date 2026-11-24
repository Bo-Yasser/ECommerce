using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Common.Options;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Caching;


public sealed class HybridEmailOtpStore(
    HybridCache cache,
    IOtpProtector otpProtector,
    IOptions<EmailVerificationSettings> options) : IEmailOtpStore
{
    private readonly EmailVerificationSettings _settings = options.Value;

    public async Task SaveAsync(string email, EmailOtpPayload payload, CancellationToken ct = default)
    {
        var cacheKey = BuildCacheKey(email);

        var entryOptions = new HybridCacheEntryOptions
        {
            Expiration = TimeSpan.FromMinutes(_settings.ExpirationMinutes),
            LocalCacheExpiration = TimeSpan.FromMinutes(_settings.ExpirationMinutes)
        };


        await cache.SetAsync(cacheKey, payload, entryOptions, cancellationToken: ct);
    }

    public async Task<(EmailOtpPayload Payload, bool IsValid)?> ValidateAndConsumeAsync(string email, string code, CancellationToken ct = default)
    {
        var cacheKey = BuildCacheKey(email);

        var payload = await cache.TryGetAsync<EmailOtpPayload>(cacheKey, ct);

        // Check Existence / Expiration
        if (payload is null) return null;

        var isValidCode = otpProtector.Verify("password-reset", email, code, payload.CodeHash);
        // Validate Code
        if (!isValidCode)
        {
            var updatedPayload = payload with { FailedAttempts = payload.FailedAttempts + 1 };
            await SaveAsync(email, updatedPayload, ct);

            return (updatedPayload, false);
        }

        // The Consume-Once Guarantee
        await cache.RemoveAsync(cacheKey, ct);

        return (payload, true);
    }

    public async Task RemoveAsync(string email, CancellationToken ct = default)
    {
        var cacheKey = BuildCacheKey(email);
        await cache.RemoveAsync(cacheKey, ct);
    }

    public async Task<EmailOtpPayload?> GetAsync(string email, CancellationToken ct = default)
    {
        var cacheKey = BuildCacheKey(email);
        var payload = await cache.TryGetAsync<EmailOtpPayload>(cacheKey, ct);

        if (payload is null) return null;
        return payload;
    }

    public async Task<bool> IsLockedOutAsync(
        string email,
        CancellationToken ct = default)
    {
        var marker = await cache.TryGetAsync<string>(
            BuildLockoutCacheKey(email),
            ct);

        return marker is not null;
    }

    public async Task SetLockoutAsync(
        string email,
        CancellationToken ct = default)
    {
        var duration = TimeSpan.FromMinutes(_settings.LockMinutes);

        var entryOptions = new HybridCacheEntryOptions
        {
            Expiration = duration,
            LocalCacheExpiration = duration
        };

        await cache.SetAsync(
            BuildLockoutCacheKey(email),
            "locked",
            entryOptions,
            cancellationToken: ct);
    }

    private static string BuildCacheKey(string email)
        => $"email-otp:{email.Trim().ToLowerInvariant()}";

    private static string BuildLockoutCacheKey(string email)
        => $"email-otp-lockout:{email.Trim().ToLowerInvariant()}";
}
