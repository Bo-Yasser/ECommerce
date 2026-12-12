using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.UseCases.Common.Interfaces;
using MediatR;

namespace ECommerce.UseCases.Features.AdminUsers.Commands.SetUserLock;

public sealed class SetUserLockCommandHandler(
    ICurrentUserService currentUser,
    IIdentityService identityService) : IRequestHandler<SetUserLockCommand, Result>
{
    public async Task<Result> Handle(SetUserLockCommand request, CancellationToken cancellationToken)
    {
        if (request.UserId == currentUser.UserId)
            return Result.Failure(IdentityErrors.CannotModifySelf);

        return await identityService.SetLockoutAsync(
            request.UserId,
            request.Locked,
            cancellationToken);
    }
}
