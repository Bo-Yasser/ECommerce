using ECommerce.UseCases.Common.Models;

namespace ECommerce.UseCases.Common.Validations;

public static class CurrencyPriceOverridesValidation
{
    public static bool HasUniqueCurrencyCodes(IReadOnlyList<CurrencyPriceInput>? prices)
    {
        if (prices is null)
            return true;

        var seenCurrencies = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var price in prices)
        {
            if (price is null)
                continue;

            if (string.IsNullOrWhiteSpace(price.CurrencyCode))
                continue;

            var currencyCode = price.CurrencyCode.Trim();

            if (!seenCurrencies.Add(currencyCode))
                return false;
        }

        return true;
    }

    public static bool ContainsNoNullItems(IReadOnlyList<CurrencyPriceInput>? prices)
    {
        return prices is null || prices.All(price => price is not null);
    }
}