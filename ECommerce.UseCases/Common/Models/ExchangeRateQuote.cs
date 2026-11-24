namespace ECommerce.UseCases.Common.Models;

public sealed record ExchangeRateQuote(
    string BaseCurrency,
    string QuoteCurrency,
    decimal Rate,
    DateOnly RateDate,
    string Provider);