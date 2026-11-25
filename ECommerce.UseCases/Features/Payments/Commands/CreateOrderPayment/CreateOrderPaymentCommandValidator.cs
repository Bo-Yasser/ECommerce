
using ECommerce.Domain.Entities.OrderAggregate;
using FluentValidation;

namespace ECommerce.UseCases.Features.Payments.Commands.CreateOrderPayment;

public sealed class CreateOrderPaymentCommandValidator : AbstractValidator<CreateOrderPaymentCommand>
{
    public CreateOrderPaymentCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty()
            .WithMessage("Order Id is required.");

        RuleFor(x => x.PaymentProvider)
            .NotEmpty()
            .MaximumLength(PaymentAttempt.MaxPaymentProviderLength)
            .Matches("^[a-zA-Z0-9-]+$")
            .WithMessage("Payment provider is invalid.");
    }
}
