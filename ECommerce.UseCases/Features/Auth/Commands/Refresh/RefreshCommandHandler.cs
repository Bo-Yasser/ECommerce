using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Exceptions;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Options;
using ECommerce.UseCases.Features.Auth.Responses;
using MediatR;
using Microsoft.Extensions.Options;

namespace ECommerce.UseCases.Features.Auth.Commands.Refresh;

public sealed class RefreshCommandHandler(
    IIdentityService identityService,
    IJwtTokenGenerator jwtTokenGenerator,
    IRefreshTokenGenerator refreshTokenGenerator,
    IRefreshTokenRepository refreshTokenRepository,
    IIdentityUnitOfWork identityUnitOfWork,
    IRefreshTokenHasher refreshTokenHasher,
    IOptions<JwtSettings> options)
    : IRequestHandler<RefreshCommand, Result<AuthResponse>>
{
    private readonly JwtSettings _jwtSettings = options.Value;

    public async Task<Result<AuthResponse>> Handle(
        RefreshCommand request,
        CancellationToken cancellationToken)
    {
        var tokenValue = request.Token?.Trim();

        if (string.IsNullOrWhiteSpace(tokenValue))
            return Result<AuthResponse>.Failure(AuthErrors.InvalidRefreshToken);

        var oldRefreshTokenHash = refreshTokenHasher.Hash(tokenValue);

        var existingToken =await refreshTokenRepository.GetByTokenHashAsync(
            oldRefreshTokenHash,
            cancellationToken);

        if (existingToken is null)
            return Result<AuthResponse>.Failure(AuthErrors.InvalidRefreshToken);

        var userId = existingToken.UserId;
        var sessionId = existingToken.SessionId;

        if (existingToken.RevokedOn is not null)
        {
            await refreshTokenRepository.RevokeActiveTokensForSessionAsync(
                userId,
                sessionId,
                cancellationToken);

            return Result<AuthResponse>.Failure(AuthErrors.CompromisedSession);
        }

        if (existingToken.IsExpired)
            return Result<AuthResponse>.Failure(AuthErrors.RefreshTokenExpired);

        var userResult = await identityService.GetUserByIdAsync(userId);

        if (userResult.IsFailure)
            return Result<AuthResponse>.Failure(IdentityErrors.UserNotFound);

        var user = userResult.Value;

        var roles = await identityService.GetRolesAsync(user.UserId);

        var accessToken = jwtTokenGenerator.GenerateToken(
            user.UserId,
            user.Email,
            user.DisplayName,
            roles,
            user.SecurityStamp,
            sessionId);

        var newRawRefreshToken = refreshTokenGenerator.GenerateRefreshToken();

        var newRefreshTokenHash = refreshTokenHasher.Hash(newRawRefreshToken);

        var refreshTokenResult = RefreshToken.Create(
            newRefreshTokenHash,
            DateTimeOffset.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
            user.UserId,
            sessionId);

        if (refreshTokenResult.IsFailure)
            return Result<AuthResponse>.Failure(refreshTokenResult.Error!);

        await identityUnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            existingToken.Revoke();

            refreshTokenRepository.Add(refreshTokenResult.Value);

            await identityUnitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            await refreshTokenRepository.RevokeActiveTokensForSessionAsync(
                userId,
                sessionId,
                cancellationToken);

            return Result<AuthResponse>.Failure(AuthErrors.CompromisedSession);
        }
        catch
        {
            await identityUnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }

        return Result<AuthResponse>.Success(
            new AuthResponse(
                accessToken.AccessToken,
                newRawRefreshToken,
                accessToken.ExpireAtUtc));
    }
}