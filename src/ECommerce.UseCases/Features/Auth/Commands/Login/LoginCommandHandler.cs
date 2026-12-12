using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Options;
using ECommerce.UseCases.Features.Auth.Responses;
using MediatR;
using Microsoft.Extensions.Options;

namespace ECommerce.UseCases.Features.Auth.Commands.Login;

public sealed class LoginCommandHandler(
    IIdentityService identityService,
    IPendingRegistrationStore pendingStore,
    IJwtTokenGenerator jwtTokenGenerator,
    IRefreshTokenGenerator refreshTokenGenerator,
    IRefreshTokenRepository refreshTokenRepository,
    IRefreshTokenHasher refreshTokenHasher,
    IOptions<JwtSettings> jwtOptions) 
    : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    private readonly JwtSettings _jwtSettings = jwtOptions.Value;

    public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        var password = request.Password;

        // Check if email is not confirmed
        var pendingUser = await pendingStore.GetAsync(email, cancellationToken);
        if (pendingUser is not null)
            return Result<AuthResponse>.Failure(AuthErrors.EmailNotConfirmed);


        // validate request
        var validatedResult = await identityService.ValidateCredentialsAsync(email, password);

        if (validatedResult.IsFailure)
            return Result<AuthResponse>.Failure(validatedResult.Error!);

        var user = validatedResult.Value;

        // get user roles
        var roles = await identityService.GetRolesAsync(user.UserId);

        var sessionId = Guid.NewGuid();

        // create Access token
        var accessToken = jwtTokenGenerator.GenerateToken(
            user.UserId,
            email,
            user.DisplayName,
            roles,
            user.SecurityStamp,
            sessionId);

        // create string RefreshToken
        var rawRefreshToken = refreshTokenGenerator.GenerateRefreshToken();

        // hash raw refresh token to store in the database
        var refreshTokenHash = refreshTokenHasher.Hash(rawRefreshToken);

        // create RefreshToken entity
        var refreshTokenResult = Domain.Entities.RefreshToken.Create(
            refreshTokenHash,
            DateTimeOffset.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
            user.UserId,
            sessionId);

        if (refreshTokenResult.IsFailure)
            return Result<AuthResponse>.Failure(refreshTokenResult.Error!);

        // limit sessions/devices
        var activeTokens = await refreshTokenRepository.GetActiveTokensForUserAsync(user.UserId, cancellationToken);

        if (activeTokens.Count >= _jwtSettings.MaxSessionsLimit)
        {
            int excessCount = activeTokens.Count - _jwtSettings.MaxSessionsLimit + 1;

            var tokensToRevoke = activeTokens.OrderBy(t => t.CreatedAt).Take(excessCount);

            foreach (var token in tokensToRevoke)
            {
                token.Revoke();
            }
        }

        // add RefreshToken to the database
        refreshTokenRepository.Add(refreshTokenResult.Value);
        await refreshTokenRepository.SaveChangesAsync(cancellationToken);

        var response = new AuthResponse(
            accessToken.AccessToken,
            rawRefreshToken,
            accessToken.ExpireAtUtc);

        return Result<AuthResponse>.Success(response);
    }

}
