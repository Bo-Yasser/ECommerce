using System.Linq.Expressions;
using ECommerce.Domain.Entities;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Features.DeliveryMethods.Responses;

namespace ECommerce.UseCases.Features.DeliveryMethods.Specifications;

public static class DeliveryMethodPricingExpressions
{
    public static Expression<Func<DeliveryMethod, decimal>> EffectivePrice(
        string currency,
        string baseCurrency,
        decimal exchangeRate)
    {
        if (string.Equals(
                currency,
                baseCurrency,
                StringComparison.OrdinalIgnoreCase))
        {
            return method => method.BasePriceUsd;
        }

        return method =>
            method.PriceOverrides
                .Where(price =>
                    price.CurrencyCode == currency)
                .Select(price => (decimal?)price.Amount)
                .FirstOrDefault()
            ?? Math.Round(
                method.BasePriceUsd * exchangeRate,
                2);
    }

    public static Expression<Func<DeliveryMethod, DeliveryMethodResponse>> ToResponse(
        string currency,
        string baseCurrency,
        decimal exchangeRate)
    {
        if (string.Equals(
                currency,
                baseCurrency,
                StringComparison.OrdinalIgnoreCase))
        {
            return method => new DeliveryMethodResponse(
                method.Id,
                method.Name,
                method.Description,
                method.BasePriceUsd,
                currency,
                method.BasePriceUsd,
                method.PriceOverrides
                    .Select(price =>
                        new CurrencyPriceOverrideResponse(
                            price.CurrencyCode,
                            price.Amount))
                    .ToList(),
                method.EstimatedDeliveryTime,
                method.IsAvailable,
                method.DisplayOrder,
                method.RowVersion);
        }

        return method => new DeliveryMethodResponse(
            method.Id,
            method.Name,
            method.Description,
            method.PriceOverrides
                .Where(price =>
                    price.CurrencyCode == currency)
                .Select(price => (decimal?)price.Amount)
                .FirstOrDefault()
            ?? Math.Round(
                method.BasePriceUsd * exchangeRate,
                2),
            currency,
            method.BasePriceUsd,
            method.PriceOverrides
                .Select(price =>
                    new CurrencyPriceOverrideResponse(
                        price.CurrencyCode,
                        price.Amount))
                .ToList(),

            method.EstimatedDeliveryTime,
            method.IsAvailable,
            method.DisplayOrder,
            method.RowVersion);
    }

    public static Expression<Func<DeliveryMethod, object?>> EffectivePriceForSort(
        string currency,
        string baseCurrency,
        decimal exchangeRate)
    {
        var selector = EffectivePrice(
            currency,
            baseCurrency,
            exchangeRate);

        var convertedBody = Expression.Convert(
            selector.Body,
            typeof(object));

        return Expression.Lambda<Func<DeliveryMethod, object?>>(
            convertedBody,
            selector.Parameters);
    }
}