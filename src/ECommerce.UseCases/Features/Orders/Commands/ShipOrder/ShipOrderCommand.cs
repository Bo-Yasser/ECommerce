using ECommerce.Domain.Common;
using MediatR;

namespace ECommerce.UseCases.Features.Orders.Commands.ShipOrder;

public sealed record ShipOrderCommand(
    Guid OrderId,
    string Carrier,
    string TrackingNumber,
    byte[] RowVersion) : IRequest<Result>;
