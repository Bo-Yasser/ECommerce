using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.Pricing;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Common.Options;

namespace ECommerce.UseCases.Common.Utilities;
/// <summary>
/// Convert from CurrencyPriceInput to CurrencyPriceOverride and respect CurrencySettings
/// </summary>
public static class CurrencyPriceOverrideFactory
{
    public static Result<IReadOnlyList<CurrencyPriceOverride>> Create(
        IEnumerable<CurrencyPriceInput>? inputs,
        CurrencySettings settings)
    {
        var result = new List<CurrencyPriceOverride>();

        foreach (var input in inputs ?? [])
        {
            if (string.IsNullOrWhiteSpace(input.CurrencyCode))
                return Result<IReadOnlyList<CurrencyPriceOverride>>.Failure(PricingErrors.InvalidCurrencyCode);

            var currency = input.CurrencyCode
                .Trim()
                .ToLowerInvariant();

            var isSupported = settings.SupportedCurrencies
                .Any(supportedCurrency =>
                    string.Equals(
                        supportedCurrency.Trim(),
                        currency,
                        StringComparison.OrdinalIgnoreCase));

            if (!isSupported)
                return Result<IReadOnlyList<CurrencyPriceOverride>>.Failure(PricingErrors.UnsupportedCurrency);

            if (string.Equals(
                    currency,
                    settings.BaseCurrency.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            {
                return Result<IReadOnlyList<CurrencyPriceOverride>>.Failure(PricingErrors.InvalidCurrencyPrice);
            }

            var priceResult = CurrencyPriceOverride.Create(
                currency,
                input.Amount);

            if (priceResult.IsFailure)
                return Result<IReadOnlyList<CurrencyPriceOverride>>.Failure(priceResult.Error!);

            result.Add(priceResult.Value);
        }

        var duplicateExists = result
            .GroupBy(price => price.CurrencyCode,
                StringComparer.OrdinalIgnoreCase)
            .Any(group => group.Count() > 1);

        if (duplicateExists)
            return Result<IReadOnlyList<CurrencyPriceOverride>>.Failure(PricingErrors.DuplicateCurrencyPrice);

        return Result<IReadOnlyList<CurrencyPriceOverride>>.Success(result);
    }
}