using ECommerce.UseCases.Common.Models;

namespace ECommerce.UseCases.Features.DeliveryMethods.Responses;

public sealed record DeliveryMethodResponse(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    string Currency,
    decimal BasePriceUsd,
    IReadOnlyList<CurrencyPriceOverrideResponse> PriceOverrides,
    string EstimatedDeliveryTime,
    bool IsAvailable,
    int DisplayOrder,
    byte[] RowVersion);