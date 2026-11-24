using FluentValidation;

namespace ECommerce.UseCases.Features.DeliveryMethods.Queries.GetDeliveryMethods;

public sealed class GetDeliveryMethodsQueryValidator : AbstractValidator<GetDeliveryMethodsQuery>
{
    public GetDeliveryMethodsQueryValidator()
    {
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
