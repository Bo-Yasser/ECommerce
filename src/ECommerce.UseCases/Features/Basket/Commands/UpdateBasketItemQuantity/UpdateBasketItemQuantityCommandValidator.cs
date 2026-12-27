using ECommerce.Domain.Entities;
using FluentValidation;

namespace ECommerce.UseCases.Features.Basket.Commands.UpdateBasketItemQuantity;

public sealed class UpdateBasketItemQuantityCommandValidator : AbstractValidator<UpdateBasketItemQuantityCommand>
{
    public UpdateBasketItemQuantityCommandValidator()
    {
        RuleFor(command => command.ProductId)
            .NotEmpty()
            .WithMessage("Product Id is mandatory for quantity updates.");

        RuleFor(command => command.Quantity)
            .InclusiveBetween(BasketItem.MinQuantity, BasketItem.MaxQuantity)
            .WithMessage($"Quantity must be between {BasketItem.MinQuantity} and {BasketItem.MaxQuantity}.");
    }
}