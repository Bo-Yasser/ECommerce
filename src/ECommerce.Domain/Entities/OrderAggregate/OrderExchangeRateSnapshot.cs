using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using System.Diagnostics.CodeAnalysis;

namespace ECommerce.Domain.Entities.OrderAggregate;

public sealed class OrderExchangeRateSnapshot
{
    public const int MaxCurrencyCodeLength = 3;
    public const int MaxProviderLength = 100;


    public string BaseCurrency { get; private set; } = null!;

    public string QuoteCurrency { get; private set; } = null!;

    public decimal Rate { get; private set; }

    public DateOnly RateDate { get; private set; }

    public string Provider { get; private set; } = null!;
    private OrderExchangeRateSnapshot() { }

    public static Result<OrderExchangeRateSnapshot> Create(
        string? baseCurrency,
        string? quoteCurrency,
        decimal rate,
        DateOnly rateDate,
        string? provider)
    {
        if (!IsValidCurrencyCode(baseCurrency))
            return Result<OrderExchangeRateSnapshot>.Failure(OrderErrors.InvalidBaseCurrency);

        if (!IsValidCurrencyCode(quoteCurrency))
            return Result<OrderExchangeRateSnapshot>.Failure(OrderErrors.InvalidQuoteCurrency);

        var normalizedBaseCurrency = baseCurrency.Trim().ToLowerInvariant();
        var normalizedQuoteCurrency = quoteCurrency.Trim().ToLowerInvariant();

        if (string.Equals(
            normalizedBaseCurrency,
            normalizedQuoteCurrency,
            StringComparison.OrdinalIgnoreCase))
        {
            return Result<OrderExchangeRateSnapshot>.Failure(OrderErrors.SameCurrencies);
        }

        if (rate <= 0)
            return Result<OrderExchangeRateSnapshot>.Failure(OrderErrors.InvalidRate);

        if (rateDate == default)
            return Result<OrderExchangeRateSnapshot>.Failure(OrderErrors.InvalidRateDate);

        if (string.IsNullOrWhiteSpace(provider))
            return Result<OrderExchangeRateSnapshot>.Failure(OrderErrors.ProviderRequired);

        var normalizedProvider = provider.Trim();

        if (normalizedProvider.Length > MaxProviderLength)
            return Result<OrderExchangeRateSnapshot>.Failure(OrderErrors.ProviderTooLong);

        var snapshot = new OrderExchangeRateSnapshot
        {
            BaseCurrency = normalizedBaseCurrency,
            QuoteCurrency = normalizedQuoteCurrency,
            Rate = rate,
            RateDate = rateDate,
            Provider = normalizedProvider
        };

        return Result<OrderExchangeRateSnapshot>.Success(snapshot);
    }

    private static bool IsValidCurrencyCode([NotNullWhen(true)] string? currencyCode)
    {
        return !string.IsNullOrWhiteSpace(currencyCode)
            && currencyCode.Trim().Length == MaxCurrencyCodeLength
            && currencyCode.Trim().All(char.IsAsciiLetter);
    }
}