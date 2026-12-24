using ECommerce.Domain.Common;
using ECommerce.Domain.Entities.ProductAggregate;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Common.Validations;
using FluentValidation;

namespace ECommerce.UseCases.Features.Products.Commands.CreateProduct;

public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator(IValidator<CurrencyPriceInput> currencyPriceInputValidator)
    {
        RuleFor(command => command.Name)
            .NotEmpty()
            .WithMessage("Product name is required.")
            .MaximumLength(Product.MaxNameLength)
            .WithMessage($"Product name must not exceed {Product.MaxNameLength} characters.");

        RuleFor(command => command.Description)
            .NotEmpty()
            .WithMessage("Product description is required.")
            .MaximumLength(Product.MaxDescriptionLength)
            .WithMessage($"Product description must not exceed {Product.MaxDescriptionLength} characters.");

        RuleFor(command => command.BasePriceUsd)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Price must be greater than or equal to 0.")
            .Must(MoneyRules.HasValidScale)
            .WithMessage($"Price must not contain more than {MoneyRules.Scale} decimal places.");

        RuleFor(command => command.MainPictureContent)
            .Must(content => content is { CanRead: true })
            .WithMessage("Product main picture must be a readable stream.");

        RuleFor(command => command.ProductTypeId)
            .NotEmpty()
            .WithMessage("Product type is required.");

        RuleFor(command => command.ProductBrandId)
            .NotEmpty()
            .WithMessage("Product brand is required.");

        RuleFor(command => command.Sku)
            .NotEmpty()
            .WithMessage("SKU is required.")
            .MaximumLength(Product.MaxSkuLength)
            .WithMessage($"SKU cannot exceed {Product.MaxSkuLength} characters.")
            .Matches("^[A-Z0-9_-]+$")
            .WithMessage("SKU can only contain uppercase letters, numbers, dashes, and underscores.");

        RuleFor(command => command.PriceOverrides)
            .Must(CurrencyPriceOverridesValidation.ContainsNoNullItems)
            .WithMessage("Price overrides cannot contain null items.");

        RuleFor(command => command.PriceOverrides)
            .Must(CurrencyPriceOverridesValidation.HasUniqueCurrencyCodes)
            .WithMessage("Each currency can have only one price override.");

        RuleForEach(command => command.PriceOverrides)
            .SetValidator(currencyPriceInputValidator);
    }
}