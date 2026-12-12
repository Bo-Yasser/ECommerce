using ECommerce.Domain.Entities.OrderAggregate;
using FluentValidation;

namespace ECommerce.UseCases.Features.Orders.Commands.ShipOrder;

public sealed class ShipOrderCommandValidator : AbstractValidator<ShipOrderCommand>
{
    public ShipOrderCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("Order Id is required and cannot be empty.");

        RuleFor(x => x.RowVersion)
            .NotEmpty().WithMessage("Row Version is required and cannot be empty.");

        RuleFor(x => x.Carrier)
            .NotEmpty().WithMessage("Carrier is required and cannot be empty.")
            .MaximumLength(Order.MaxCarrierLength).WithMessage($"Carrier must not exceed {Order.MaxCarrierLength} characters.");

        RuleFor(x => x.TrackingNumber)
            .NotEmpty().WithMessage("Tracking Number is required and cannot be empty.")
            .MaximumLength(Order.MaxTrackingNumberLength).WithMessage($"Tracking Number must not exceed {Order.MaxTrackingNumberLength} characters.");
    }
}
