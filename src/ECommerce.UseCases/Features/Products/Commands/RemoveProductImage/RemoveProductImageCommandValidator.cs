using FluentValidation;

namespace ECommerce.UseCases.Features.Products.Commands.RemoveProductImage;

public sealed class RemoveProductImageCommandValidator : AbstractValidator<RemoveProductImageCommand>
{
    public RemoveProductImageCommandValidator()
    {
        RuleFor(command => command.ProductId)
            .NotEmpty()
            .WithMessage("Product id is required.");

        RuleFor(command => command.ImageId)
            .NotEmpty()
            .WithMessage("Product image id is required.");

        RuleFor(command => command.RowVersion)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(rowVersion => rowVersion.Length == 8)
            .WithMessage("A valid SQL Server product row version is required.");
    }
}
