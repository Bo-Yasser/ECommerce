using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.Pricing;
using ECommerce.Domain.Entities.ProductAggregate;

namespace ECommerce.UseCases.Common.Utilities;

public static class CurrencyPriceResolver
{
    public static Result<decimal> Resolve(
        Product product,
        string currency,
        string baseCurrency,
        decimal exchangeRate)
    {
        return Resolve(
            product.BasePriceUsd,
            product.PriceOverrides,
            currency,
            baseCurrency,
            exchangeRate);
    }

    public static Result<decimal> Resolve(
        DeliveryMethod deliveryMethod,
        string currency,
        string baseCurrency,
        decimal exchangeRate)
    {
        return Resolve(
            deliveryMethod.BasePriceUsd,
            deliveryMethod.PriceOverrides,
            currency,
            baseCurrency,
            exchangeRate);
    }

    private static Result<decimal> Resolve(
        decimal basePriceUsd,
        IEnumerable<CurrencyPriceOverride> priceOverrides,
        string currency,
        string baseCurrency,
        decimal exchangeRate)
    {
        if (string.IsNullOrWhiteSpace(currency) ||
            string.IsNullOrWhiteSpace(baseCurrency))
        {
            return Result<decimal>.Failure(PricingErrors.InvalidCurrencyCode);
        }

        if (string.Equals(
            currency,
            baseCurrency,
            StringComparison.OrdinalIgnoreCase))
        {
            return Result<decimal>.Success(basePriceUsd);
        }

        var explicitPrice = priceOverrides.FirstOrDefault(
            price => string.Equals(
                price.CurrencyCode,
                currency,
                StringComparison.OrdinalIgnoreCase));

        if (explicitPrice is not null)
            return Result<decimal>.Success(explicitPrice.Amount);

        if (exchangeRate <= 0)
            return Result<decimal>.Failure(PricingErrors.InvalidExchangeRate);

        var convertedPrice = decimal.Round(
            basePriceUsd * exchangeRate,
            MoneyRules.Scale);

        return Result<decimal>.Success(convertedPrice);
    }
}