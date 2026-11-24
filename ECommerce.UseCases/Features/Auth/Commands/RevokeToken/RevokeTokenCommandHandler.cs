using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Interfaces;
using MediatR;

namespace ECommerce.UseCases.Features.Auth.Commands.RevokeToken;

public sealed class RevokeTokenCommandHandler(
    IRefreshTokenRepository refreshTokenRepository,
    IRefreshTokenHasher refreshTokenHasher) 
    : IRequestHandler<RevokeTokenCommand, Result>
{
    public async Task<Result> Handle(RevokeTokenCommand request, CancellationToken cancellationToken)
    {
        if (request.Token is null)
            return Result.Failure(RefreshTokenErrors.InvalidRefreshToken);

        var refreshTokenHash = refreshTokenHasher.Hash(request.Token.Trim());

        var existingToken = await refreshTokenRepository.GetByTokenHashAsync(
            refreshTokenHash,
            cancellationToken);

        if (existingToken is null || !existingToken.IsActive)
            return Result.Success();

        existingToken.Revoke();
        await refreshTokenRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
