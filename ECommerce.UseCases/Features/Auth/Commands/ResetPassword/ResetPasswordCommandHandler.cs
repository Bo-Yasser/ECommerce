using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Common.Options;
using MediatR;
using Microsoft.Extensions.Options;

namespace ECommerce.UseCases.Features.Auth.Commands.ResetPassword;

public sealed class ResetPasswordCommandHandler(
    IIdentityService identityService,
    IEmailOtpStore emailOtpStore,
    IOtpProtector otpProtector,
    IOptions<EmailVerificationSettings> options)
    : IRequestHandler<ResetPasswordCommand, Result>
{
    private readonly EmailVerificationSettings _settings = options.Value;
    public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        var otpCode = request.OtpCode.Trim();
        var newPassword = request.NewPassword;

        if (await emailOtpStore.IsLockedOutAsync(email, cancellationToken))
        {
            return Result.Failure(AuthErrors.AccountLocked with
            {
                Message = "Too many failed attempts. Please try again later."
            });
        }

        var currentPayload = await emailOtpStore.GetAsync(
            email,
            cancellationToken);
        if (currentPayload is null)
            return Result.Failure(AuthErrors.InvalidPasswordResetOtp);

        var otpIsValid = otpProtector.Verify(
            "password-reset",
            email,
            otpCode,
            currentPayload.CodeHash);

        var otpAlreadyConsumed = false;

        if (!otpIsValid)
        {
            var validation = await emailOtpStore.ValidateAndConsumeAsync(
                email,
                otpCode,
                cancellationToken);

            if (validation is null)
                return Result.Failure(AuthErrors.InvalidPasswordResetOtp);

            var (payload, isValid) = validation.Value;

            if (!isValid)
            {
                return await HandleInvalidOtpAsync(
                    email,
                    payload,
                    cancellationToken);
            }

            // The payload changed between the initial read and validation,
            // and the current code was consumed successfully.
            otpAlreadyConsumed = true;
        }

        var userResult = await identityService.GetUserByEmailAsync(email);

        if (userResult.IsFailure)
            return Result.Failure(IdentityErrors.UserNotFound);


        if (!otpAlreadyConsumed)
        {
            var validation = await emailOtpStore.ValidateAndConsumeAsync(
                email,
                otpCode,
                cancellationToken);

            if (validation is null)
                return Result.Failure(AuthErrors.InvalidPasswordResetOtp);

            var (payload, isValid) = validation.Value;

            if (!isValid)
            {
                return await HandleInvalidOtpAsync(
                    email,
                    payload,
                    cancellationToken);
            }
        }

        var resetPasswordResult = await identityService.ResetPasswordAsync(
            userResult.Value.UserId,
            newPassword,
            cancellationToken);

        if (resetPasswordResult.IsFailure)
            return Result.Failure(resetPasswordResult.Error!);

        return Result.Success();
    }
    private async Task<Result> HandleInvalidOtpAsync(
        string email,
        EmailOtpPayload payload,
        CancellationToken cancellationToken)
    {
        if (payload.FailedAttempts >= _settings.MaxFailedAttempts)
        {
            await emailOtpStore.SetLockoutAsync(
                email,
                cancellationToken);

            await emailOtpStore.RemoveAsync(
                email,
                cancellationToken);

            return Result.Failure(AuthErrors.OtpRequestLimitExceeded with
            {
                Message = "Too many failed attempts. Please try again later."
            });
        }

        var remainingAttempts = _settings.MaxFailedAttempts - payload.FailedAttempts;

        return Result.Failure(AuthErrors.InvalidVerificationCode with
        {
            Message = $"Invalid verification code. You have {remainingAttempts} attempt(s) remaining."
        });
    }
}
