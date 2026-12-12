using FluentValidation;
using Microsoft.Extensions.Options;
using System.Text;

namespace ECommerce.UseCases.Common.Options;

public class JwtSettingsValidator : AbstractValidator<JwtSettings>, IValidateOptions<JwtSettings>
{
    public JwtSettingsValidator()
    {
        RuleFor(settings => settings.SecretKey)
            .Must(key =>
                !string.IsNullOrWhiteSpace(key) &&
                Encoding.UTF8.GetByteCount(key) >= 32)
            .WithMessage("JWT SecretKey must contain at least 32 UTF-8 bytes.");

        RuleFor(j => j.Issuer)
            .NotEmpty()
            .WithMessage("Issuer is required.");

        RuleFor(j => j.Audience)
            .NotEmpty()
            .WithMessage("Audience is required.");

        RuleFor(j => j.AccessTokenExpirationMinutes)
            .GreaterThan(0)
            .WithMessage("AccessTokenExpirationMinutes must be greater than 0.");

        RuleFor(j => j.RefreshTokenExpirationDays)
            .GreaterThan(0)
            .WithMessage("RefreshTokenExpirationDays must be greater than 0.");

        RuleFor(settings => settings.MaxSessionsLimit)
            .GreaterThan(0)
            .WithMessage("MaxSessionsLimit must be greater than zero.");
    }
    public ValidateOptionsResult Validate(string? name, JwtSettings options)
    {
        var validationResult = base.Validate(options);

        if (validationResult.IsValid)
        {
            return ValidateOptionsResult.Success;
        }

        var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
        return ValidateOptionsResult.Fail(errors);
    }
}
