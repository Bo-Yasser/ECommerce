using ECommerce.Domain.Common;
using ECommerce.Domain.Entities.ProductAggregate;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Common.Validations;
using FluentValidation;

namespace ECommerce.UseCases.Features.Products.Commands.UpdateProduct;

public sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator(IValidator<CurrencyPriceInput> currencyPriceInputValidator)
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Product Id is required");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(Product.MaxNameLength).WithMessage($"Product name must not exceed {Product.MaxNameLength} characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Product description is required.")
            .MaximumLength(Product.MaxDescriptionLength).WithMessage($"Product description must not exceed {Product.MaxDescriptionLength} characters.");

        RuleFor(x => x.BasePriceUsd)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Price must be greater than or equal to 0.")
            .Must(MoneyRules.HasValidScale)
            .WithMessage($"Price must not contain more than {MoneyRules.Scale} decimal places.");

        RuleFor(x => x.ProductTypeId)
            .NotEmpty().WithMessage("Product type is required.");

        RuleFor(x => x.ProductBrandId)
            .NotEmpty().WithMessage("Product brand is required.");

        RuleFor(x => x.Sku)
            .NotEmpty().WithMessage("SKU is required.")
            .MaximumLength(50).WithMessage("SKU cannot exceed 50 characters.")
            .Matches("^[A-Z0-9_-]+$").WithMessage("SKU can only contain letters, numbers, dashes, and underscores.");

        RuleFor(x => x.RowVersion)
            .NotEmpty().WithMessage("Row Version is required and cannot be empty.");

        RuleFor(x => x.PriceOverrides)
            .Must(CurrencyPriceOverridesValidation.ContainsNoNullItems)
            .WithMessage("Price overrides cannot contain null items.");

        RuleFor(x => x.PriceOverrides)
            .Must(CurrencyPriceOverridesValidation.HasUniqueCurrencyCodes)
            .WithMessage("Each currency can have only one price override.");

        RuleForEach(x => x.PriceOverrides)
            .SetValidator(currencyPriceInputValidator);
    }
}
