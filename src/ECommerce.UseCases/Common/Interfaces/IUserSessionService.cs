using ECommerce.Domain.Common;

namespace ECommerce.UseCases.Common.Interfaces;
public interface IUserSessionService
{
    Task<Result> RevokeAllSessionsAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<bool> IsAccessTokenCurrentAsync(
        Guid userId,
        string securityStamp,
        Guid sessionId,
        CancellationToken cancellationToken = default);
    Task<Result> RevokeOtherSessionsAsync(
        Guid userId,
        Guid currentSessionId,
        CancellationToken cancellationToken = default);
}