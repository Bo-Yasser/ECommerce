using ECommerce.Domain.Entities.OrderAggregate;
using ECommerce.Domain.Enums;

namespace ECommerce.UseCases.Features.Orders.Responses;

public sealed record OrderResponse(
    Guid Id,
    Guid UserId,
    OrderStatus OrderStatus,
    PaymentStatus PaymentStatus,
    Guid DeliveryMethodId,
    OrderDeliveryMethodResponse DeliveryMethod,
    ShippingAddressResponse ShippingAddress,
    string Currency,
    ExchangeRateQuoteResponse? ExchangeRateQuote,
    decimal SubTotal,
    decimal ShippingCost,
    decimal Total,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? PaidAtUtc,
    DateTimeOffset? ShippedAtUtc,
    DateTimeOffset? DeliveredAtUtc,
    string? Carrier,
    string? TrackingNumber,
    IReadOnlyList<OrderItemResponse> OrderItems,
    byte[] RowVersion)
{
    public static OrderResponse From(Order order)
    {
        return new(
            order.Id,
            order.UserId,
            order.OrderStatus,
            order.PaymentStatus,
            order.DeliveryMethodId,
            OrderDeliveryMethodResponse.From(order.DeliveryMethod),
            ShippingAddressResponse.From(order.ShippingAddress),
            order.Currency,
            ExchangeRateQuoteResponse.From(order.ExchangeRateSnapshot),
            order.SubTotal,
            order.ShippingCost,
            order.Total,
            order.CreatedAt,
            order.PaidAtUtc,
            order.ShippedAtUtc,
            order.DeliveredAtUtc,
            order.Carrier,
            order.TrackingNumber,
            order.Items.Select(OrderItemResponse.From).ToList(),
            order.RowVersion);
    }
}