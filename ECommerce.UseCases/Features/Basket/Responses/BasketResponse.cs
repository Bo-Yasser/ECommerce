namespace ECommerce.UseCases.Features.Basket.Responses;

public sealed record BasketResponse(
    Guid BuyerId,
    string Currency,
    IReadOnlyList<BasketItemResponse> Items,
    int TotalItems,
    decimal SubTotal,
    bool HasUnavailableItems,
    bool IsGuest);