using ECommerce.Domain.Common;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Models;
using MediatR;

namespace ECommerce.UseCases.Features.AdminUsers.Queries.GetUserDetails;

public sealed class GetUserDetailsQueryHandler(IIdentityService identityService)
    : IRequestHandler<GetUserDetailsQuery, Result<UserDetails>>
{
    public async Task<Result<UserDetails>> Handle(GetUserDetailsQuery request, CancellationToken cancellationToken)
        => await identityService.GetUserDetailsAsync(request.UserId);
}
