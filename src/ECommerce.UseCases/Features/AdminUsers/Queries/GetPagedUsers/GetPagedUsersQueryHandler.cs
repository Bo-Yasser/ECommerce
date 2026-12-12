using ECommerce.Domain.Common;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Common.Pagination;
using MediatR;

namespace ECommerce.UseCases.Features.AdminUsers.Queries.GetPagedUsers;

public sealed class GetPagedUsersQueryHandler(
    IIdentityService identityService) 
    : IRequestHandler<GetPagedUsersQuery, Result<PagedResult<UserSummary>>>
{
    public async Task<Result<PagedResult<UserSummary>>> Handle(GetPagedUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await identityService.GetPagedUsersAsync(
            request.PageNumber,
            request.PageSize,
            request.Filters,
            request.SortBy,
            request.SortDescending,
            cancellationToken);

        return Result<PagedResult<UserSummary>>.Success(users);
    }
}
