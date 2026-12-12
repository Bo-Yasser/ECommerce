using ECommerce.Domain.Common;
using ECommerce.UseCases.Common.Models;
using MediatR;

namespace ECommerce.UseCases.Features.DeliveryMethods.Commands.CreateDeliveryMethod;

public sealed record CreateDeliveryMethodCommand(
    string Name,
    decimal Price,
    string EstimatedDeliveryTime,
    string? Description = null,
    bool IsAvailable = true,
    int DisplayOrder = 0,
    IReadOnlyList<CurrencyPriceInput>? PriceOverrides = null) : IRequest<Result<Guid>>;
