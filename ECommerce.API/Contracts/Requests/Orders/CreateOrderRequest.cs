namespace ECommerce.API.Contracts.Requests.Orders;

public sealed record CreateOrderRequest(
    Guid ShippingAddressId,
    Guid DeliveryMethodId,
    string? Currency = null);
