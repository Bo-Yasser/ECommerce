using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace ECommerce.Infrastructure.ExchangeRates;

public sealed class FrankfurterExchangeRateService(
    HttpClient httpClient,
    IMemoryCache cache,
    ILogger<FrankfurterExchangeRateService> logger)
    : IExchangeRateService
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(6);

    public async Task<Result<ExchangeRateQuote>> GetRateAsync(
        string baseCurrency,
        string quoteCurrency,
        CancellationToken cancellationToken = default)
    {
        if (!IsCurrencyCode(baseCurrency) ||
            !IsCurrencyCode(quoteCurrency))
        {
            return Result<ExchangeRateQuote>.Failure(PricingErrors.InvalidCurrencyCode);
        }

        baseCurrency = baseCurrency.Trim().ToLowerInvariant();
        quoteCurrency = quoteCurrency.Trim().ToLowerInvariant();

        if (baseCurrency == quoteCurrency)
        {
            return Result<ExchangeRateQuote>.Success(
                new ExchangeRateQuote(
                    baseCurrency,
                    quoteCurrency,
                    1m,
                    DateOnly.FromDateTime(DateTime.UtcNow),
                    "Identity"));
        }

        var cacheKey = $"exchange-rate:{baseCurrency}:{quoteCurrency}";

        if (cache.TryGetValue(
                cacheKey,
                out ExchangeRateQuote? cachedQuote) &&
            cachedQuote is not null)
        {
            return Result<ExchangeRateQuote>.Success(cachedQuote);
        }

        try
        {
            var response =
                await httpClient.GetFromJsonAsync<FrankfurterRateResponse>(
                    $"v2/rate/{baseCurrency}/{quoteCurrency}",
                    cancellationToken);

            if (response is null)
            {
                return Result<ExchangeRateQuote>.Failure(PricingErrors.ExchangeRateUnavailable);
            }

            if (response.Rate <= 0m ||
                !string.Equals(
                    response.BaseCurrency,
                    baseCurrency,
                    StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(
                    response.QuoteCurrency,
                    quoteCurrency,
                    StringComparison.OrdinalIgnoreCase))
            {
                logger.LogWarning(
                    "Frankfurter returned an invalid rate for {BaseCurrency}/{QuoteCurrency}.",
                    baseCurrency,
                    quoteCurrency);

                return Result<ExchangeRateQuote>.Failure(PricingErrors.InvalidExchangeRate);
            }

            var quote = new ExchangeRateQuote(
                baseCurrency,
                quoteCurrency,
                response.Rate,
                response.Date,
                "Frankfurter");

            cache.Set(cacheKey, quote, CacheDuration);

            return Result<ExchangeRateQuote>.Success(quote);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception) when (
            exception is HttpRequestException
                or TaskCanceledException
                or JsonException)
        {
            logger.LogWarning(
                exception,
                "Failed to retrieve the exchange rate for {BaseCurrency}/{QuoteCurrency}.",
                baseCurrency,
                quoteCurrency);

            return Result<ExchangeRateQuote>.Failure(PricingErrors.ExchangeRateUnavailable);
        }
    }

    private static bool IsCurrencyCode(string? currency)
    {
        return !string.IsNullOrWhiteSpace(currency) &&
               currency.Trim().Length == 3 &&
               currency.Trim().All(char.IsAsciiLetter);
    }

    private sealed record FrankfurterRateResponse(
        [property: JsonPropertyName("date")] DateOnly Date,
        [property: JsonPropertyName("base")] string BaseCurrency,
        [property: JsonPropertyName("quote")] string QuoteCurrency,
        [property: JsonPropertyName("rate")] decimal Rate);
}