namespace ECommerce.API.Contracts.Requests.Orders;
public sealed record ShipOrderRequest(
    string Carrier,
    string TrackingNumber,
    byte[] RowVersion);
