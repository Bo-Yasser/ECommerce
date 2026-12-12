using ECommerce.Domain.Entities.OrderAggregate;
using FluentValidation;

namespace ECommerce.UseCases.Features.Orders.Commands.CreateOrder;

public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.ShippingAddressId)
            .NotEmpty()
            .WithMessage("Shipping address is required.");

        RuleFor(x => x.DeliveryMethodId)
            .NotEmpty()
            .WithMessage("Delivery method is required.");

        RuleFor(x => x.Currency)
            .Must(currency =>
                currency is null ||
                (!string.IsNullOrWhiteSpace(currency) &&
                 currency.Trim().Length == 3 &&
                 currency.Trim().All(char.IsAsciiLetter)))
            .WithMessage("Currency must be a valid three-letter currency code when provided.");

        RuleFor(x => x.IdempotencyKey)
            .MaximumLength(Order.MaxIdempotencyKeyLength)
            .When(x => !string.IsNullOrWhiteSpace(x.IdempotencyKey));
    }
}