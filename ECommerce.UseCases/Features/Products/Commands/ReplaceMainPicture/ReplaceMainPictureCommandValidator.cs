using FluentValidation;

namespace ECommerce.UseCases.Features.Products.Commands.ReplaceMainPicture;

public sealed class ReplaceMainPictureCommandValidator : AbstractValidator<ReplaceMainPictureCommand>
{
    public ReplaceMainPictureCommandValidator()
    {
        RuleFor(command => command.ProductId)
            .NotEmpty()
            .WithMessage("Product id is required.");

        RuleFor(command => command.Content)
            .Must(content => content is { CanRead: true })
            .WithMessage("Image content must be a readable stream.");

        RuleFor(command => command.RowVersion)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(rowVersion => rowVersion.Length == 8)
            .WithMessage("A valid SQL Server product row version is required.");
    }
}