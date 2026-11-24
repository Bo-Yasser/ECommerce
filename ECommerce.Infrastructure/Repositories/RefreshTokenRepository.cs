using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Infrastructure.Identity;
using ECommerce.UseCases.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public sealed class RefreshTokenRepository(
    IdentityStoreDbContext dbContext,
    ICurrentUserService currentUserService) : IRefreshTokenRepository
{
    public void Add(RefreshToken refreshToken)
    {
        dbContext.RefreshTokens.Add(refreshToken);
    }
    public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken)
    {
        return await dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken);
    }

    public async Task<IReadOnlyList<RefreshToken>> GetActiveTokensForUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;

        return await GetActiveTokensQuery(now)
            .Where(token => token.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RefreshToken>> GetActiveTokensForSessionAsync(
        Guid userId,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;

        return await GetActiveTokensQuery(now)
            .Where(token =>
                token.UserId == userId &&
                token.SessionId == sessionId)
            .ToListAsync(cancellationToken);
    }

    public async Task RevokeActiveTokensForUserAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var updatedById = currentUserService.UserId;

        await GetActiveTokensQuery(now)
            .Where(token => token.UserId == userId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(token => token.RevokedOn, now)
                    .SetProperty(token => token.UpdatedAt, now)
                    .SetProperty(token => token.UpdatedById, updatedById),
                cancellationToken);
    }

    public async Task RevokeActiveTokensForSessionAsync(
        Guid userId,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var updatedById = currentUserService.UserId;

        await GetActiveTokensQuery(now)
            .Where(token =>
                token.UserId == userId &&
                token.SessionId == sessionId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(token => token.RevokedOn, now)
                    .SetProperty(token => token.UpdatedAt, now)
                    .SetProperty(token => token.UpdatedById, updatedById),
                cancellationToken);
    }

    public async Task RevokeActiveTokensExceptSessionAsync(
        Guid userId,
        Guid excludedSessionId,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var updatedById = currentUserService.UserId;

        await GetActiveTokensQuery(now)
            .Where(token =>
                token.UserId == userId &&
                token.SessionId != excludedSessionId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(token => token.RevokedOn, now)
                    .SetProperty(token => token.UpdatedAt, now)
                    .SetProperty(token => token.UpdatedById, updatedById),
                cancellationToken);
    }

    public async Task<bool> HasActiveTokenForSessionAsync(
        Guid userId,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;

        return await GetActiveTokensQuery(now)
            .AnyAsync(token =>
                token.UserId == userId &&
                token.SessionId == sessionId,
            cancellationToken);
    }

    private IQueryable<RefreshToken> GetActiveTokensQuery(DateTimeOffset now)
    {
        return dbContext.RefreshTokens
            .Where(token =>
                !token.IsDeleted &&
                token.RevokedOn == null &&
                token.ExpiresOn > now);
    }
}
