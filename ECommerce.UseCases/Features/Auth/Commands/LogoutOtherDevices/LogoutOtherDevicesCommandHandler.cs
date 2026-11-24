using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.UseCases.Common.Interfaces;
using MediatR;

namespace ECommerce.UseCases.Features.Auth.Commands.LogoutOtherDevices;

public sealed class LogoutOtherDevicesCommandHandler(
    ICurrentUserService currentUserService,
    IUserSessionService userSessionService)
    : IRequestHandler<LogoutOtherDevicesCommand, Result>
{
    public async Task<Result> Handle(LogoutOtherDevicesCommand request, CancellationToken cancellationToken)
    {
        if (currentUserService.UserId is not Guid userId ||
            currentUserService.SessionId is not Guid sessionId)
        {
            return Result.Failure(AuthErrors.InvalidAccessToken);
        }

        return await userSessionService.RevokeOtherSessionsAsync(
            userId,
            sessionId,
            cancellationToken);
    }
}

