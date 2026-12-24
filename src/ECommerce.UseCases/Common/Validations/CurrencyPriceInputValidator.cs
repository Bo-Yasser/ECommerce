using ECommerce.Domain.Common;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Common.Options;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace ECommerce.UseCases.Common.Validations;

public sealed class CurrencyPriceInputValidator : AbstractValidator<CurrencyPriceInput>
{
    public CurrencyPriceInputValidator(IOptions<CurrencySettings> options)
    {
        var settings = options.Value;

        var supportedCurrencies = settings.SupportedCurrencies
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Select(code => code.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var baseCurrency = settings.BaseCurrency.Trim();

        RuleFor(x => x.CurrencyCode)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Currency code is required.")

            .Must(IsThreeLetterAsciiCode)
            .WithMessage("Currency code must contain exactly three ASCII letters.")

            .Must(code => supportedCurrencies.Contains(code.Trim(), StringComparer.OrdinalIgnoreCase))
            .WithMessage("Currency is not supported.")

            .Must(code => !string.Equals(
                code.Trim(),
                baseCurrency,
                StringComparison.OrdinalIgnoreCase))
            .WithMessage("The base currency must not have a price override.");

        RuleFor(x => x.Amount)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("Price must be greater than or equal to zero.")
            .Must(MoneyRules.HasValidScale)
            .WithMessage($"Price must not contain more than {MoneyRules.Scale} decimal places.");

    }

    private static bool IsThreeLetterAsciiCode(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return false;

        var normalized = code.Trim();

        return normalized.Length == 3 && normalized.All(char.IsAsciiLetter);
    }
}