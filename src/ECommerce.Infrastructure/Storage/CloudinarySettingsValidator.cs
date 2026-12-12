using FluentValidation;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Storage;

public sealed class CloudinarySettingsValidator : AbstractValidator<CloudinarySettings>, IValidateOptions<CloudinarySettings>
{
    public CloudinarySettingsValidator()
    {
        RuleFor(x => x.CloudName)
            .NotEmpty().WithMessage("Cloudinary CloudName is required.");

        RuleFor(x => x.ApiKey)
            .NotEmpty().WithMessage("Cloudinary ApiKey is required.");

        RuleFor(x => x.ApiSecret)
            .NotEmpty().WithMessage("Cloudinary ApiSecret is required.");

        RuleFor(x => x.PublicIdPrefix)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Cloudinary PublicIdPrefix is required.")
            .Must(x =>
                x is not null &&
                x.Trim('/').Length is > 0 and <= 100)
            .WithMessage("Cloudinary PublicIdPrefix must be non-empty and no longer than 100 characters.");
    }
    public ValidateOptionsResult Validate(
        string? name,
        CloudinarySettings options)
    {
        var result = base.Validate(options);

        return result.IsValid
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(
                result.Errors.Select(error => error.ErrorMessage));
    }
}
