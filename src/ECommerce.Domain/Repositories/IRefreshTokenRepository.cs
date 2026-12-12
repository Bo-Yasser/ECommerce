using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
    void Add(RefreshToken refreshToken);

    Task<IReadOnlyList<RefreshToken>> GetActiveTokensForUserAsync(Guid userId, CancellationToken cancellationToken);
    Task<IReadOnlyList<RefreshToken>> GetActiveTokensForSessionAsync(
        Guid userId,
        Guid sessionId,
        CancellationToken cancellationToken);

    Task<bool> HasActiveTokenForSessionAsync(
        Guid userId,
        Guid sessionId,
        CancellationToken cancellationToken);

    Task RevokeActiveTokensForSessionAsync(
        Guid userId,
        Guid sessionId,
        CancellationToken cancellationToken);

    Task RevokeActiveTokensForUserAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task RevokeActiveTokensExceptSessionAsync(
        Guid userId,
        Guid excludedSessionId,
        CancellationToken cancellationToken);
}