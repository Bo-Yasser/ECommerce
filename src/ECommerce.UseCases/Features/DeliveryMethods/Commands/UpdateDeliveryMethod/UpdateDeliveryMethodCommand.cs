using ECommerce.Domain.Common;
using ECommerce.UseCases.Common.Models;
using MediatR;

namespace ECommerce.UseCases.Features.DeliveryMethods.Commands.UpdateDeliveryMethod;

public sealed record UpdateDeliveryMethodCommand(
    Guid Id,
    string Name,
    decimal BasePriceUsd,
    string EstimatedDeliveryTime,
    string? Description,
    bool IsAvailable,
    int DisplayOrder,
    byte[] RowVersion,
    IReadOnlyList<CurrencyPriceInput>? PriceOverrides = null) : IRequest<Result>;
