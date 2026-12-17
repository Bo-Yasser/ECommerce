using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.ProductAggregate;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Options;
using ECommerce.UseCases.Common.Utilities;
using ECommerce.UseCases.Features.Products.Responses;
using ECommerce.UseCases.Features.Products.Specifications;
using MediatR;
using Microsoft.Extensions.Options;

namespace ECommerce.UseCases.Features.Products.Queries.GetProductById;

public sealed class GetProductByIdQueryHandler(
    IReadRepository<Product> repository,
    IExchangeRateService exchangeRateService,
    IOptions<CurrencySettings> currencyOptions)
    : IRequestHandler<GetProductByIdQuery, Result<ProductResponse>>
{
    private readonly CurrencySettings _currencySettings =
        currencyOptions.Value;

    public async Task<Result<ProductResponse>> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        var currencyResult = CurrencySelectionResolver.Resolve(
            request.Currency,
            _currencySettings);

        if (currencyResult.IsFailure)
            return Result<ProductResponse>.Failure(currencyResult.Error!);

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
                return Result<ProductResponse>.Failure(rateResult.Error!);

            exchangeRate = rateResult.Value.Rate;
        }

        var product = await repository.FirstOrDefaultAsync(
            new ProductByIdToResponseSpecification(
                request.Id,
                currency,
                baseCurrency,
                exchangeRate),
            cancellationToken);

        if (product is null)
            return Result<ProductResponse>.Failure(ProductErrors.NotFound);

        return Result<ProductResponse>.Success(product);
    }
}