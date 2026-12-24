using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;

namespace ECommerce.Domain.Entities.Pricing;

public sealed class CurrencyPriceOverride
{
    public string CurrencyCode { get; private set; } = null!;
    public decimal Amount { get; private set; }
    private CurrencyPriceOverride() { }

    public static Result<CurrencyPriceOverride> Create(
        string currencyCode,
        decimal amount)
    {
        if (string.IsNullOrWhiteSpace(currencyCode))
        {
            return Result<CurrencyPriceOverride>.Failure(PricingErrors.InvalidCurrencyCode);
        }

        var currency = currencyCode.Trim().ToLowerInvariant();

        if (currency.Length != 3 ||
            !currency.All(char.IsAsciiLetter))
        {
            return Result<CurrencyPriceOverride>.Failure(PricingErrors.InvalidCurrencyCode);
        }

        if (amount < 0)
            return Result<CurrencyPriceOverride>.Failure(PricingErrors.InvalidCurrencyPrice);

        if (!MoneyRules.HasValidScale(amount))
            return Result<CurrencyPriceOverride>.Failure(PricingErrors.InvalidAmountScale);

        return Result<CurrencyPriceOverride>.Success(new CurrencyPriceOverride
        {
            CurrencyCode = currency,
            Amount = amount
        });
    }

    internal Result UpdateAmount(decimal amount)
    {
        if (amount < 0)
            return Result<CurrencyPriceOverride>.Failure(PricingErrors.InvalidCurrencyPrice);

        if (!MoneyRules.HasValidScale(amount))
            return Result<CurrencyPriceOverride>.Failure(PricingErrors.InvalidAmountScale);

        Amount = amount;
        return Result.Success();
    }
}