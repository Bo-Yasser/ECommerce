using ECommerce.Domain.Common;
using ECommerce.UseCases.Common.Pagination;
using ECommerce.UseCases.Features.Products.Enums;
using ECommerce.UseCases.Features.Products.Models;
using ECommerce.UseCases.Features.Products.Responses;
using MediatR;

namespace ECommerce.UseCases.Features.Products.Queries.GetPagedProducts;

public sealed record GetPagedProductsQuery(
    int PageNumber = 1,
    int PageSize = 5,
    ProductFilters? Filters = null,
    ProductSortField SortBy = ProductSortField.Name,
    bool SortDescending = false,
    string? Currency = null)
    : IRequest<Result<PagedResult<ProductResponse>>>;