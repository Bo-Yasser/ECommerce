using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Constants;
using ECommerce.UseCases.Common.Interfaces;
using MediatR;

namespace ECommerce.UseCases.Features.AdminUsers.Commands.GrantAdminRole;

public sealed class GrantAdminRoleCommandHandler(
    IIdentityService identityService,
    ICurrentUserService currentUserService)
    : IRequestHandler<GrantAdminRoleCommand, Result>
{
    public async Task<Result> Handle(GrantAdminRoleCommand request, CancellationToken cancellationToken)
    {
        if (request.UserId == currentUserService.UserId)
            return Result.Failure(IdentityErrors.CannotModifySelf);

        return await identityService.AddToRoleAsync(request.UserId, Roles.Admin, cancellationToken);
    }
}
