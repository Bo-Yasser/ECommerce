using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Infrastructure.Identity;

public sealed class UserSessionService(
    UserManager<ApplicationUser> userManager,
    IdentityStoreDbContext dbContext,
    IRefreshTokenRepository refreshTokenRepository) : IUserSessionService
{
    public async Task<Result> RevokeAllSessionsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var ownsTransaction = dbContext.Database.CurrentTransaction is null;

        await using var transaction = ownsTransaction
            ? await dbContext.Database.BeginTransactionAsync(cancellationToken)
            : null;

        var user = await userManager.FindByIdAsync(userId.ToString());

        if(user is null)
        {
            if (ownsTransaction)
                await transaction!.RollbackAsync(cancellationToken);

            return Result.Failure(IdentityErrors.UserNotFound);
        }


        await refreshTokenRepository.RevokeActiveTokensForUserAsync(
            userId, 
            cancellationToken);

        var securityStampResult = await userManager.UpdateSecurityStampAsync(user);

        if (!securityStampResult.Succeeded)
        {
            if(ownsTransaction)
                await transaction!.RollbackAsync(cancellationToken);

            var message = string.Join(", ", securityStampResult.Errors.Select(e => e.Description));
            return Result.Failure(IdentityErrors.UpdateFailed(message));
        }


        if(ownsTransaction)
            await transaction!.CommitAsync(cancellationToken);

        return Result.Success();


    }
    public async Task<bool> IsAccessTokenCurrentAsync(
        Guid userId,
        string securityStamp,
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty ||
            sessionId == Guid.Empty ||
            string.IsNullOrWhiteSpace(securityStamp))
        {
            return false;
        }

        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            return false;

        var currentSecurityStamp = await userManager.GetSecurityStampAsync(user);

        if (!string.Equals(
                currentSecurityStamp,
                securityStamp,
                StringComparison.Ordinal))
        {
            return false;
        }

        return await refreshTokenRepository.HasActiveTokenForSessionAsync(
            userId,
            sessionId,
            cancellationToken);
    }

    public async Task<Result> RevokeOtherSessionsAsync(
        Guid userId,
        Guid currentSessionId,
        CancellationToken cancellationToken)
    {
        if (currentSessionId == Guid.Empty)
            return Result.Failure(AuthErrors.InvalidAccessToken);

        var ownsTransaction = dbContext.Database.CurrentTransaction is null;

        await using var transaction = ownsTransaction
            ? await dbContext.Database.BeginTransactionAsync(cancellationToken)
            : null;

        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null)
        {
            if (ownsTransaction)
                await transaction!.RollbackAsync(cancellationToken);

            return Result.Failure(IdentityErrors.UserNotFound);
        }

        await refreshTokenRepository.RevokeActiveTokensExceptSessionAsync(
            userId,
            currentSessionId,
            cancellationToken);

        if (ownsTransaction)
            await transaction!.CommitAsync(cancellationToken);

        return Result.Success();
    }
}
