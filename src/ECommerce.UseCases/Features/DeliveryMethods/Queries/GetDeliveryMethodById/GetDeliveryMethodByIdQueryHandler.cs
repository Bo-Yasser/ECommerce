using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Options;
using ECommerce.UseCases.Common.Utilities;
using ECommerce.UseCases.Features.DeliveryMethods.Responses;
using ECommerce.UseCases.Features.DeliveryMethods.Specifications;
using MediatR;
using Microsoft.Extensions.Options;

namespace ECommerce.UseCases.Features.DeliveryMethods.Queries.GetDeliveryMethodById;

public sealed class GetDeliveryMethodByIdQueryHandler(
    IReadRepository<DeliveryMethod> repository,
    IExchangeRateService exchangeRateService,
    IOptions<CurrencySettings> currencyOptions)
    : IRequestHandler<GetDeliveryMethodByIdQuery, Result<DeliveryMethodResponse>>
{
    private readonly CurrencySettings _currencySettings = currencyOptions.Value;
    public async Task<Result<DeliveryMethodResponse>> Handle(GetDeliveryMethodByIdQuery request, CancellationToken cancellationToken)
    {
        var currencyResult = CurrencySelectionResolver.Resolve(
            request.Currency,
            _currencySettings);

        if (currencyResult.IsFailure)
            return Result<DeliveryMethodResponse>.Failure(currencyResult.Error!);

        var currency = currencyResult.Value;

        var baseCurrency = _currencySettings.BaseCurrency
            .Trim()
            .ToLowerInvariant();

        var exchangeRate = 1m;

        if(currency != baseCurrency)
        {
            var rateResult = await exchangeRateService.GetRateAsync(
                baseCurrency,
                currency,
                cancellationToken);
            if (rateResult.IsFailure)
                return Result<DeliveryMethodResponse>.Failure(rateResult.Error!);

            exchangeRate = rateResult.Value.Rate;
        }

        var deliveryMethod = await repository.FirstOrDefaultAsync(
            new DeliveryMethodByIdToResponseSpecification(
                request.Id,
                currency,
                baseCurrency,
                exchangeRate),
            cancellationToken);

        if (deliveryMethod is null)
            return Result<DeliveryMethodResponse>.Failure(DeliveryMethodErrors.NotFound);

        return Result<DeliveryMethodResponse>.Success(deliveryMethod);
    }
}
