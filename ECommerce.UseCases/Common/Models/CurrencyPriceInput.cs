namespace ECommerce.UseCases.Common.Models;

public sealed record CurrencyPriceInput(
    string CurrencyCode,
    decimal Amount);
