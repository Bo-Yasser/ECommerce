using ECommerce.Domain.Entities;
using FluentValidation;

namespace ECommerce.UseCases.Features.Basket.Commands.AddBasketItem;

public sealed class AddBasketItemCommandValidator : AbstractValidator<AddBasketItemCommand>
{
    public AddBasketItemCommandValidator()
    {
        RuleFor(command => command.ProductId)
            .NotEmpty()
            .WithMessage("Product Id is mandatory and cannot be empty.");


        RuleFor(command => command.Quantity)
            .InclusiveBetween(BasketItem.MinQuantity, BasketItem.MaxQuantity)
            .WithMessage($"Quantity must be between {BasketItem.MinQuantity} and {BasketItem.MaxQuantity}.");
    }
}