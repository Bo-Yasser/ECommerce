using FluentValidation;

namespace ECommerce.UseCases.Features.DeliveryMethods.Queries.GetDeliveryMethodById;

public sealed class GetDeliveryMethodByIdQueryValidator : AbstractValidator<GetDeliveryMethodByIdQuery>
{
    public GetDeliveryMethodByIdQueryValidator()
    {
        RuleFor(dm => dm.Id)
            .NotEmpty()
            .WithMessage("Delivery Method Id is required");

        RuleFor(dm => dm.Currency)
            .Must(currency =>
                currency is null ||
                (!string.IsNullOrWhiteSpace(currency) &&
                 currency.Trim().Length == 3 &&
                 currency.Trim().All(char.IsAsciiLetter)))
            .WithErrorCode("DeliveryMethods.Currency.Invalid")
            .WithMessage("Currency must be a valid three-letter currency code.");
    }
}
