namespace ECommerce.UseCases.Common.Models;

public sealed record CurrencyPriceOverrideResponse(
    string CurrencyCode,
    decimal Amount);