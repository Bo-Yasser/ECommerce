using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.UseCases.Common.Options;

namespace ECommerce.UseCases.Common.Utilities;

public static class CurrencySelectionResolver
{
    public static Result<string> Resolve(
        string? requestedCurrency,
        CurrencySettings settings)
    {
        var value = requestedCurrency is null
            ? settings.DefaultCurrency
            : requestedCurrency;


        if (string.IsNullOrWhiteSpace(value))
            return Result<string>.Failure(PricingErrors.InvalidCurrencyCode);

        var currency = value.Trim().ToLowerInvariant();

        if (currency.Length != 3 || !currency.All(char.IsAsciiLetter))
            return Result<string>.Failure(PricingErrors.InvalidCurrencyCode);

        var isSupported = settings.SupportedCurrencies?.Any(
            supportedCurrency =>
                !string.IsNullOrWhiteSpace(supportedCurrency) &&
                string.Equals(
                    supportedCurrency.Trim(),
                    currency,
                    StringComparison.OrdinalIgnoreCase)) == true;

        if (!isSupported)
            return Result<string>.Failure(PricingErrors.UnsupportedCurrency);

        return Result<string>.Success(currency);
    }
}