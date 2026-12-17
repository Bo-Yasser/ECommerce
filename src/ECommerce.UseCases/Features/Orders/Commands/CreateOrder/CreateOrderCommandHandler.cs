using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.OrderAggregate;
using ECommerce.Domain.Entities.ProductAggregate;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Exceptions;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Options;
using ECommerce.UseCases.Common.Utilities;
using ECommerce.UseCases.Features.Orders.Responses;
using ECommerce.UseCases.Features.Orders.Specifications;
using MediatR;
using Microsoft.Extensions.Options;

namespace ECommerce.UseCases.Features.Orders.Commands.CreateOrder;

public sealed class CreateOrderCommandHandler(
    IUnitOfWork unitOfWork,
    IBasketStore basketStore,
    ICurrentUserService currentUserService,
    IReadRepository<Product> productsRepository,
    IRepository<DeliveryMethod> deliveryMethodsRepository,
    IReadRepository<UserAddress> userAddressesRepository,
    IRepository<Order> ordersRepository,
    IExchangeRateService exchangeRateService,
    IOptions<CurrencySettings> currencyOptions)
    : IRequestHandler<CreateOrderCommand, Result<OrderResponse>>
{
    private readonly CurrencySettings _currencySettings = currencyOptions.Value;
    public async Task<Result<OrderResponse>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        // get authenticated user id
        var userId = currentUserService.UserId;
        if (userId is null)
            return Result<OrderResponse>.Failure(OrderErrors.TokenMissing);

        var idempotencyKey = string.IsNullOrWhiteSpace(request.IdempotencyKey) 
            ? null 
            : request.IdempotencyKey.Trim();
        if(idempotencyKey is not null)
        {
            var existingOrder = await ordersRepository.FirstOrDefaultAsync(
                new OrderWithItemsByIdempotencyKeySpecification(userId.Value, idempotencyKey),
                cancellationToken);

            if (existingOrder is not null)
                return Result<OrderResponse>.Success(OrderResponse.From(existingOrder));
        }

        // resolve chosen currency and get base currency
        var currencyResult = CurrencySelectionResolver.Resolve(
            request.Currency,
            _currencySettings);

        if (currencyResult.IsFailure)
            return Result<OrderResponse>.Failure(currencyResult.Error!);

        var currency = currencyResult.Value;
        var baseCurrency = _currencySettings.BaseCurrency.Trim().ToLowerInvariant();

        // get basket for the authenticated user
        var basket = await basketStore.GetAsync(userId.Value, cancellationToken);
        
        // check if basket exist or basket is empty
        if(basket is null)
            return Result<OrderResponse>.Failure(OrderErrors.BasketNotFound);
        if (basket.Items.Count == 0)
            return Result<OrderResponse>.Failure(OrderErrors.BasketEmpty);

        // get related products
        var productsList = await productsRepository.ListAsync(
            new ProductsListWithStockByBasketItemSpecification(basket.Items),
            cancellationToken);

        // distinct the products
        var productsDictionary = productsList.ToDictionary(p => p.Id);

        // check for missing/invalid product ids
        var requestedProductCount = basket.Items
            .Select(item => item.ProductId)
            .Distinct()
            .Count();

        if (productsDictionary.Count != requestedProductCount)
            return Result<OrderResponse>.Failure(OrderErrors.ProductItemInvalidId);

        // get the delivery method
        var deliveryMethod = await deliveryMethodsRepository.FirstOrDefaultAsync(
            new DeliveryMethodByIdSpecification(request.DeliveryMethodId),
            cancellationToken);
        if(deliveryMethod is null)
            return Result<OrderResponse>.Failure(OrderErrors.OrderDeliveryMethodInvalidId);

        // get the user address
        var userAddress = await userAddressesRepository.FirstOrDefaultAsync(
            new UserAddressByIdSpecification(request.ShippingAddressId, userId.Value),
            cancellationToken);
        if (userAddress is null)
            return Result<OrderResponse>.Failure(OrderErrors.ShippingAddressNotOwned);

        foreach (var basketItem in basket.Items)
        {
            var product = productsDictionary[basketItem.ProductId];

            if (product.Stock is null)
                return Result<OrderResponse>.Failure(OrderErrors.StockNotFound);

            if (product.Stock.Quantity < basketItem.Quantity)
                return Result<OrderResponse>.Failure(StockErrors.InsufficientStock);
        }

        var needsExchangeRate = !string.Equals(
            currency,
            baseCurrency,
            StringComparison.OrdinalIgnoreCase)
            &&
            (
                basket.Items.Any(item =>
                    productsDictionary[item.ProductId].GetExplicitPrice(currency) is null)
                ||
                    deliveryMethod.GetExplicitPrice(currency) is null
            );

        OrderExchangeRateSnapshot? exchangeRateSnapshot = null;
        var exchangeRate = 1m;

        if (needsExchangeRate)
        {
            var exchangeRateResult = await exchangeRateService.GetRateAsync(
                baseCurrency,
                currency,
                cancellationToken);

            if (exchangeRateResult.IsFailure)
                return Result<OrderResponse>.Failure(exchangeRateResult.Error!);

            var quote = exchangeRateResult.Value;

            exchangeRate = exchangeRateResult.Value.Rate;

            var snapshotResult = OrderExchangeRateSnapshot.Create(
                baseCurrency: quote.BaseCurrency,
                quoteCurrency: quote.QuoteCurrency,
                rate: quote.Rate,
                rateDate: quote.RateDate,
                provider: quote.Provider);

            if (snapshotResult.IsFailure)
                return Result<OrderResponse>.Failure(snapshotResult.Error!);

            exchangeRateSnapshot = snapshotResult.Value;
            exchangeRate = exchangeRateSnapshot.Rate;
        }

        var preparedOrderItems =
            new List<(BasketItem BasketItem,
                      Product Product,
                      ProductItemOrdered Snapshot)>();

        foreach (var basketItem in basket.Items)
        {
            var product = productsDictionary[basketItem.ProductId];

            var productPriceResult = CurrencyPriceResolver.Resolve(
                product,
                currency,
                baseCurrency,
                exchangeRate);

            if (productPriceResult.IsFailure)
                return Result<OrderResponse>.Failure(productPriceResult.Error!);

            var itemOrderedResult = ProductItemOrdered.Create(
                product.Sku,
                product.Name,
                product.MainPictureUrl,
                productPriceResult.Value);

            if (itemOrderedResult.IsFailure)
                return Result<OrderResponse>.Failure(itemOrderedResult.Error!);

            preparedOrderItems.Add((
                basketItem,
                product,
                itemOrderedResult.Value));

        }

        var deliveryMethodPriceResult = CurrencyPriceResolver.Resolve(
            deliveryMethod,
            currency,
            baseCurrency,
            exchangeRate);

        if (deliveryMethodPriceResult.IsFailure)
            return Result<OrderResponse>.Failure(deliveryMethodPriceResult.Error!);

        // create order 
        var orderResult = Order.Create(
            id: Guid.NewGuid(),
            userId: userId.Value,
            deliveryMethod: deliveryMethod,
            userAddress: userAddress,
            currency: currency,
            resolvedDeliveryMethodPrice: deliveryMethodPriceResult.Value,
            exchangeRateSnapshot: exchangeRateSnapshot,
            idempotencyKey: idempotencyKey);

        if (orderResult.IsFailure)
            return Result<OrderResponse>.Failure(orderResult.Error!);

        var order = orderResult.Value;
        

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            // loop on prepared order items
            foreach(var preparedItem in preparedOrderItems)
            {

                // deduct the product stock
                var deductResult = preparedItem.Product.Stock.Deduct(
                    amount: preparedItem.BasketItem.Quantity,
                    type: StockTransactionType.OrderDeduction,
                    notes: "System Auto-Deduction for Order Placement",
                    referenceId: order.Id);
                
                if (deductResult.IsFailure)
                {
                    await unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return Result<OrderResponse>.Failure(deductResult.Error!);
                }


                // add order item
                var addOrderItemResult = order.AddItem(
                    productId: preparedItem.BasketItem.ProductId,
                    itemOrdered: preparedItem.Snapshot,
                    quantity: preparedItem.BasketItem.Quantity);

                if (addOrderItemResult.IsFailure)
                {
                    await unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return Result<OrderResponse>.Failure(addOrderItemResult.Error!);
                }
            }

            // add order to the database
            ordersRepository.Add(order);

            // commit the changes
            await unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            return Result<OrderResponse>.Failure(OrderErrors.ConcurrencyConflict);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
        // delete the basket from the cache
        await basketStore.DeleteAsync(userId.Value, cancellationToken);

        return Result<OrderResponse>.Success(OrderResponse.From(order));

    }
}
