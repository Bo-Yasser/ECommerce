using ECommerce.Domain.Common;
using ECommerce.UseCases.Common.Enums;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Common.Pagination;
using MediatR;

namespace ECommerce.UseCases.Features.AdminUsers.Queries.GetPagedUsers;

public sealed record GetPagedUsersQuery(
    int PageNumber = 1,
    int PageSize = 5,
    UserFilter? Filters = null,
    UserSortField SortBy = UserSortField.CreatedAt,
    bool SortDescending = true)
    : IRequest<Result<PagedResult<UserSummary>>>;