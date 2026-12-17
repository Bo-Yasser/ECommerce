using ECommerce.Domain.Common;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Options;
using ECommerce.UseCases.Common.Pagination;
using ECommerce.UseCases.Common.Utilities;
using ECommerce.UseCases.Features.Products.Responses;
using ECommerce.UseCases.Features.Products.Specifications;
using Microsoft.Extensions.Options;
using MediatR;
using ECommerce.Domain.Entities.ProductAggregate;

namespace ECommerce.UseCases.Features.Products.Queries.GetPagedProducts;

public sealed class GetPagedProductsQueryHandler(
    IReadRepository<Product> repository,
    IExchangeRateService exchangeRateService,
    IOptions<CurrencySettings> currencyOptions)
    : IRequestHandler<GetPagedProductsQuery, Result<PagedResult<ProductResponse>>>
{
    private readonly CurrencySettings _currencySettings = currencyOptions.Value;

    public async Task<Result<PagedResult<ProductResponse>>> Handle(
        GetPagedProductsQuery request,
        CancellationToken cancellationToken)
    {
        var currencyResult = CurrencySelectionResolver.Resolve(
            request.Currency,
            _currencySettings);

        if (currencyResult.IsFailure)
            return Result<PagedResult<ProductResponse>>.Failure(currencyResult.Error!);

        var currency = currencyResult.Value;

        var baseCurrency = _currencySettings.BaseCurrency
            .Trim()
            .ToLowerInvariant();

        var exchangeRate = 1m;

        if (currency != baseCurrency)
        {
            var rateResult = await exchangeRateService.GetRateAsync(
                baseCurrency,
                currency,
                cancellationToken);

            if (rateResult.IsFailure)
                return Result<PagedResult<ProductResponse>>.Failure(rateResult.Error!);

            exchangeRate = rateResult.Value.Rate;
        }

        var countSpec = new ProductsFilterSpecification(request.Filters);

        var listSpec = new PagedProductsSpecification(
            filters: request.Filters,
            sortBy: request.SortBy,
            sortDescending: request.SortDescending,
            pageNumber: request.PageNumber,
            pageSize: request.PageSize,
            currency: currency,
            baseCurrency: baseCurrency,
            exchangeRate: exchangeRate);

        var productsCount = await repository.CountAsync(
            countSpec,
            cancellationToken);

        var products = await repository.ListAsync(
            listSpec,
            cancellationToken);

        return Result<PagedResult<ProductResponse>>.Success(
            new PagedResult<ProductResponse>(
                products,
                productsCount));
    }
}