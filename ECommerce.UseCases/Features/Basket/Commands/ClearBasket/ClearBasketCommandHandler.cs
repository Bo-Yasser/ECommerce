using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Features.Basket.Responses;
using MediatR;

namespace ECommerce.UseCases.Features.Basket.Commands.ClearBasket;

public sealed class ClearBasketCommandHandler(
    IBasketStore basketStore,
    ICurrentUserService currentUserService,
    IBasketResponseBuilder basketResponseBuilder)
    : IRequestHandler<ClearBasketCommand, Result<BasketResponse>>
{
    public async Task<Result<BasketResponse>> Handle(ClearBasketCommand request, CancellationToken cancellationToken)
    {
        var isGuest = !currentUserService.IsAuthenticated;
        var buyerId = currentUserService.BuyerId;

        if(buyerId is null)
        {
            var newGuestId = Guid.NewGuid();

            var emptyBasketResult = Domain.Entities.Basket.CreateEmpty(newGuestId);

            if (emptyBasketResult.IsFailure)
                return Result<BasketResponse>.Failure(emptyBasketResult.Error!);

            return await basketResponseBuilder.BuildAsync(
                emptyBasketResult.Value,
                isGuest,
                request.Currency,
                cancellationToken);
        }

        await basketStore.DeleteAsync(buyerId.Value, cancellationToken);

        var clearedBasketResult = Domain.Entities.Basket.CreateEmpty(buyerId.Value);

        if (clearedBasketResult.IsFailure)
            return Result<BasketResponse>.Failure(clearedBasketResult.Error!);

        return await basketResponseBuilder.BuildAsync(
            clearedBasketResult.Value,
            isGuest,
            request.Currency,
            cancellationToken);
    }
}
