using FluentValidation;
using Microsoft.Extensions.Options;

namespace ECommerce.UseCases.Common.Options;

public sealed class CurrencySettingsValidator
    : AbstractValidator<CurrencySettings>,
      IValidateOptions<CurrencySettings>
{
    public CurrencySettingsValidator()
    {
        RuleFor(x => x.BaseCurrency)
            .Must(IsCurrencyCode)
            .WithMessage("Base currency must be a three-letter currency code.");

        RuleFor(x => x.DefaultCurrency)
            .Must(IsCurrencyCode)
            .WithMessage("Default currency must be a three-letter currency code.");

        RuleFor(x => x.SupportedCurrencies)
            .Must(currencies =>
                currencies is { Length: > 0 } &&
                currencies.All(IsCurrencyCode) &&
                currencies
                    .Select(currency => currency.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count() == currencies.Length)
            .WithMessage(
                "Supported currencies must contain unique three-letter currency codes.");

        RuleFor(x => x)
            .Must(settings =>
                IsCurrencyCode(settings.DefaultCurrency) &&
                settings.SupportedCurrencies is not null &&
                settings.SupportedCurrencies.Any(currency =>
                    !string.IsNullOrWhiteSpace(currency) &&
                    string.Equals(
                        currency.Trim(),
                        settings.DefaultCurrency.Trim(),
                        StringComparison.OrdinalIgnoreCase)))
            .WithMessage(
                "Default currency must be included in SupportedCurrencies.");
    }

    private static bool IsCurrencyCode(string? currency)
    {
        return !string.IsNullOrWhiteSpace(currency) &&
               currency.Trim().Length == 3 &&
               currency.Trim().All(char.IsAsciiLetter);
    }

    public ValidateOptionsResult Validate(
        string? name,
        CurrencySettings options)
    {
        var result = base.Validate(options);

        return result.IsValid
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(
                result.Errors.Select(error => error.ErrorMessage));
    }
}
