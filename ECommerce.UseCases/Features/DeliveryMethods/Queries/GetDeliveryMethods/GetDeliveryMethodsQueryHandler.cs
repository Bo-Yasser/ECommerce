using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Options;
using ECommerce.UseCases.Common.Utilities;
using ECommerce.UseCases.Features.DeliveryMethods.Responses;
using ECommerce.UseCases.Features.DeliveryMethods.Specifications;
using MediatR;
using Microsoft.Extensions.Options;

namespace ECommerce.UseCases.Features.DeliveryMethods.Queries.GetDeliveryMethods;

public sealed class GetDeliveryMethodsQueryHandler(
    IReadRepository<DeliveryMethod> repository,
    IExchangeRateService exchangeRateService,
    IOptions<CurrencySettings> currencyOptions)
    : IRequestHandler<GetDeliveryMethodsQuery, Result<IReadOnlyList<DeliveryMethodResponse>>>
{
    private readonly CurrencySettings _currencySettings = currencyOptions.Value;

    public async Task<Result<IReadOnlyList<DeliveryMethodResponse>>> Handle(
        GetDeliveryMethodsQuery request,
        CancellationToken cancellationToken)
    {
        var currencyResult = CurrencySelectionResolver.Resolve(
            request.Currency,
            _currencySettings);

        if (currencyResult.IsFailure)
            return Result<IReadOnlyList<DeliveryMethodResponse>>.Failure(currencyResult.Error!);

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
                return Result<IReadOnlyList<DeliveryMethodResponse>>.Failure(rateResult.Error!);

            exchangeRate = rateResult.Value.Rate;
        }

        var deliveryMethods = await repository.ListAsync(
            new DeliveryMethodsListSpecification(
                availableOnly: request.AvailableOnly,
                search: request.Search,
                currency: currency,
                baseCurrency: baseCurrency,
                exchangeRate: exchangeRate),
            cancellationToken);

        return Result<IReadOnlyList<DeliveryMethodResponse>>.Success(deliveryMethods);
    }
}