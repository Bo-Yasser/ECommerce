using FluentValidation;

namespace ECommerce.UseCases.Features.Products.Queries.GetProductById;

public sealed class GetProductByIdQueryValidator : AbstractValidator<GetProductByIdQuery>
{
    public GetProductByIdQueryValidator()
    {
        RuleFor(p => p.Id)
            .NotEmpty()
            .WithMessage("Product Id is required");

        RuleFor(p => p.Currency)
            .Must(currency =>
                currency is null ||
                (!string.IsNullOrWhiteSpace(currency) &&
                 currency.Trim().Length == 3 &&
                 currency.Trim().All(char.IsAsciiLetter)))
            .WithErrorCode("Products.Currency.Invalid")
            .WithMessage("Currency must be a valid three-letter currency code.");
    }
}
