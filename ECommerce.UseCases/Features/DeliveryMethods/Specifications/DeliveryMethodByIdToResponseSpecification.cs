using ECommerce.Domain.Entities;
using ECommerce.UseCases.Features.DeliveryMethods.Responses;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Features.DeliveryMethods.Specifications;

public sealed class DeliveryMethodByIdToResponseSpecification
    : Specification<DeliveryMethod, DeliveryMethodResponse>
{
    public DeliveryMethodByIdToResponseSpecification(
        Guid id,
        string currency = "usd",
        string baseCurrency = "usd",
        decimal exchangeRate = 1m)
    {
        Query
            .Where(method => method.Id == id)
            .Select(
                DeliveryMethodPricingExpressions.ToResponse(
                    currency,
                    baseCurrency,
                    exchangeRate));
    }
}