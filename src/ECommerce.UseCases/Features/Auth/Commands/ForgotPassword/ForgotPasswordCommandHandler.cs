using ECommerce.Domain.Common;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Common.Options;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ECommerce.UseCases.Features.Auth.Commands.ForgotPassword;

public sealed class ForgotPasswordCommandHandler(
    IIdentityService identityService,
    IEmailService emailService,
    IOtpProtector otpProtector,
    IOtpGenerator otpGenerator,
    IEmailOtpStore emailOtpStore,
    ILogger<ForgotPasswordCommandHandler> logger,
    IOptions<EmailVerificationSettings> options)
    : IRequestHandler<ForgotPasswordCommand, Result>
{
    private readonly EmailVerificationSettings _settings = options.Value;

    public async Task<Result> Handle(
        ForgotPasswordCommand request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();

        // Return the same public result if a lockout is active.
        if (await emailOtpStore.IsLockedOutAsync(email, cancellationToken))
            return Result.Success();

        var userResult = await identityService.GetUserByEmailAsync(email);

        if (userResult.IsFailure)
            return Result.Success();

        var user = userResult.Value;

        var pendingOtp = await emailOtpStore.GetAsync(email, cancellationToken);

        if (pendingOtp is not null)
        {
            // Defensive fallback
            if (pendingOtp.FailedAttempts >= _settings.MaxFailedAttempts)
            {
                await emailOtpStore.SetLockoutAsync(email, cancellationToken);

                await emailOtpStore.RemoveAsync(email, cancellationToken);

                return Result.Success();
            }

            var nextAllowedResendTime = pendingOtp.LastOtpSendTime.AddMinutes(_settings.MaxMinutesToSendOtp);

            if (DateTimeOffset.UtcNow < nextAllowedResendTime)
                return Result.Success();
        }

        var otpCode = otpGenerator.GenerateCode(_settings.CodeLength);

        var otpHash = otpProtector.Protect(
            "password-reset",
            email,
            otpCode);

        var payload = new EmailOtpPayload(
            CodeHash: otpHash,
            FailedAttempts: 0,
            LastOtpSendTime: DateTimeOffset.UtcNow);

        await emailOtpStore.SaveAsync(email, payload, cancellationToken);

        var subject = "E-Commerce Forgot Password Verification";
        var body =$"Welcome {user.DisplayName}! Your verification code is: {otpCode}. It expires in {_settings.ExpirationMinutes} minutes.";

        try
        {
            await emailService.SendEmailAsync(
                email,
                subject,
                body,
                cancellationToken);
        }
        catch (OperationCanceledException)
        {
            await RestorePreviousOtpAsync(
                email,
                pendingOtp);

            throw;
        }
        catch (Exception exception)
        {
            await RestorePreviousOtpAsync(
                email,
                pendingOtp);

            logger.LogError(
                exception,
                "Failed to send a password reset OTP email.");

            // Preserve the same public response used when no account exists.
            return Result.Success();
        }

        return Result.Success();


    }
    private async Task RestorePreviousOtpAsync(
        string email,
        EmailOtpPayload? previousPayload)
    {
        try
        {
            if (previousPayload is null)
            {
                await emailOtpStore.RemoveAsync(
                    email,
                    CancellationToken.None);

                return;
            }

            await emailOtpStore.SaveAsync(
                email,
                previousPayload,
                CancellationToken.None);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Failed to restore the previous password reset OTP state.");
        }

    }
}
