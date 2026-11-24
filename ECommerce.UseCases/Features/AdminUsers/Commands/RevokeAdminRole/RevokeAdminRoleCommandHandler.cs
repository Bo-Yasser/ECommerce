using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Constants;
using ECommerce.UseCases.Common.Interfaces;
using MediatR;

namespace ECommerce.UseCases.Features.AdminUsers.Commands.RevokeAdminRole;

public sealed class RevokeAdminRoleCommandHandler(
    IIdentityService identityService,
    ICurrentUserService currentUserService)
    : IRequestHandler<RevokeAdminRoleCommand, Result>
{
    public async Task<Result> Handle(RevokeAdminRoleCommand request, CancellationToken cancellationToken)
    {
        if (request.UserId == currentUserService.UserId)
            return Result.Failure(IdentityErrors.CannotModifySelf);

        return await identityService.RemoveFromRoleAsync(request.UserId, Roles.Admin, cancellationToken);
    }
}
