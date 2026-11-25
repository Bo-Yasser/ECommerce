using FluentValidation;
using Microsoft.Extensions.Options;

namespace ECommerce.UseCases.Common.Options;

public sealed class StripeSettingsValidator : AbstractValidator<StripeSettings>, IValidateOptions<StripeSettings>
{
    public StripeSettingsValidator()
    {
        RuleFor(x => x.SecretKey)
            .NotEmpty()
            .WithMessage("Stripe Secret Key is required.");

        RuleFor(x => x.PublishableKey)
            .NotEmpty()
            .WithMessage("Stripe Publishable Key is required.");

        RuleFor(x => x.WebhookSecret)
            .NotEmpty()
            .WithMessage("Stripe Webhook Secret is required.");
    }

    public ValidateOptionsResult Validate(
        string? name,
        StripeSettings options)
    {
        var validationResult = base.Validate(options);

        if (validationResult.IsValid)
            return ValidateOptionsResult.Success;

        var errors = validationResult.Errors
            .Select(error => error.ErrorMessage)
            .ToList();

        return ValidateOptionsResult.Fail(errors);
    }
}