using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.UseCases.Common.Interfaces;
using MediatR;

namespace ECommerce.UseCases.Features.Users.Commands.ChangePassword;

public sealed class ChangePasswordCommandHandler(
    IIdentityService identityService,
    ICurrentUserService currentUserService)
    : IRequestHandler<ChangePasswordCommand, Result>
{
    public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        if (currentUserService.UserId is not Guid userId ||
            currentUserService.SessionId is not Guid sessionId)
        {
            return Result.Failure(AuthErrors.InvalidAccessToken);
        }

        return await identityService.ChangePasswordAsync(
            userId,
            sessionId,
            request.CurrentPassword,
            request.NewPassword,
            request.RevokeOtherSessions,
            cancellationToken);
    }
}
