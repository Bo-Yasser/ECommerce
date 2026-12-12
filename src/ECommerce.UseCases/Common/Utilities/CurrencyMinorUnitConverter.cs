using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;

namespace ECommerce.UseCases.Common.Utilities;

public static class CurrencyMinorUnitConverter
{
    private static readonly HashSet<string> ZeroDecimalCurrencies =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "bif",
            "clp",
            "djf",
            "gnf",
            "jpy",
            "kmf",
            "krw",
            "mga",
            "pyg",
            "rwf",
            "vnd",
            "vuv",
            "xaf",
            "xof",
            "xpf"
        };

    // Stripe uses a two-decimal API representation for these
    // currencies, but fractional currency units aren't chargeable.
    private static readonly HashSet<string> WholeUnitTwoDecimalCurrencies = 
        new(StringComparer.OrdinalIgnoreCase)
        {
            "isk",
            "ugx"
        };

    public static Result<long> ToMinorUnits(
        decimal amount,
        string currency)
    {
        if (amount <= 0 || string.IsNullOrWhiteSpace(currency))
            return Result<long>.Failure(PaymentErrors.InvalidMinorUnitAmount);

        var normalizedCurrency = currency.Trim().ToLowerInvariant();

        if (WholeUnitTwoDecimalCurrencies.Contains(normalizedCurrency) &&
            amount != decimal.Truncate(amount))
        {
            return Result<long>.Failure(PaymentErrors.InvalidMinorUnitAmount);
        }

        var multiplier =
            ZeroDecimalCurrencies.Contains(normalizedCurrency)
                ? 1m
                : 100m;

        var scaledAmount = amount * multiplier;

        // Reject values that cannot be represented exactly
        if (scaledAmount != decimal.Truncate(scaledAmount))
            return Result<long>.Failure(PaymentErrors.InvalidMinorUnitAmount);

        // Conservative general limit for the currencies supported
        if (scaledAmount > 99_999_999m)
            return Result<long>.Failure(PaymentErrors.InvalidMinorUnitAmount);

        return Result<long>.Success((long)scaledAmount);
    }
}