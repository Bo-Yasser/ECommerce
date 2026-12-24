using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Common.Validations;
using FluentValidation;

namespace ECommerce.UseCases.Features.DeliveryMethods.Commands.UpdateDeliveryMethod;
public sealed class UpdateDeliveryMethodCommandValidator : AbstractValidator<UpdateDeliveryMethodCommand>
{
    public UpdateDeliveryMethodCommandValidator(IValidator<CurrencyPriceInput> currencyPriceInputValidator)
    {
        RuleFor(dm => dm.Id)
            .NotEmpty().WithMessage("Delivery method Id is required.");

        RuleFor(dm => dm.Name)
            .NotEmpty().WithMessage("Delivery method name is required.")
            .MaximumLength(DeliveryMethod.MaxNameLength)
            .WithMessage($"Delivery method name must not exceed {DeliveryMethod.MaxNameLength} characters.");

        RuleFor(dm => dm.BasePriceUsd)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Price must be greater than or equal to 0.")
            .Must(MoneyRules.HasValidScale)
            .WithMessage($"Price must not contain more than {MoneyRules.Scale} decimal places.");

        RuleFor(dm => dm.EstimatedDeliveryTime)
            .NotEmpty().WithMessage("Estimated delivery time is required.")
            .MaximumLength(DeliveryMethod.MaxDeliveryTimeLength)
            .WithMessage($"Estimated delivery time must not exceed {DeliveryMethod.MaxDeliveryTimeLength} characters.");

        RuleFor(dm => dm.Description)
            .MaximumLength(DeliveryMethod.MaxDescriptionLength)
            .WithMessage($"Description must not exceed {DeliveryMethod.MaxDescriptionLength} characters.")
            .When(dm => !string.IsNullOrWhiteSpace(dm.Description));

        RuleFor(dm => dm.DisplayOrder)
            .InclusiveBetween(0, DeliveryMethod.MaxDisplayOrderNumber)
            .WithMessage($"Display order must be between 0 and {DeliveryMethod.MaxDisplayOrderNumber}.");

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
