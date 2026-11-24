using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using ECommerce.UseCases.Features.Basket.Responses;

namespace ECommerce.UseCases.Common.Interfaces;

public interface IBasketResponseBuilder
{
    Task<Result<BasketResponse>> BuildAsync(
        Basket basket,
        bool isGuest,
        string? requestedCurrency,
        CancellationToken cancellationToken = default);
}