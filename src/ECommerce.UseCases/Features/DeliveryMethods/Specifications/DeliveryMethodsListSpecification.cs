using ECommerce.Domain.Entities;
using ECommerce.UseCases.Features.DeliveryMethods.Responses;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Features.DeliveryMethods.Specifications;

public sealed class DeliveryMethodsListSpecification
    : Specification<DeliveryMethod, DeliveryMethodResponse>
{
    public DeliveryMethodsListSpecification(
        bool availableOnly = false,
        string? search = null,
        string currency = "usd",
        string baseCurrency = "usd",
        decimal exchangeRate = 1m)
    {
        var query = Query;

        if (availableOnly)
        {
            query.Where(method => method.IsAvailable);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();

            query.Where(method =>
                method.Name.Contains(term) ||
                (method.Description != null &&
                 method.Description.Contains(term)) ||
                method.EstimatedDeliveryTime.Contains(term));
        }

        var priceExpression = DeliveryMethodPricingExpressions.EffectivePriceForSort(
            currency,
            baseCurrency,
            exchangeRate);

        query
            .OrderBy(method => method.DisplayOrder)
            .ThenBy(priceExpression)
            .ThenBy(method => method.Name)
            .Select(
                DeliveryMethodPricingExpressions.ToResponse(
                    currency,
                    baseCurrency,
                    exchangeRate));
    }
}