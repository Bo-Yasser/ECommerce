using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.ProductAggregate;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Options;
using ECommerce.UseCases.Common.Utilities;
using ECommerce.UseCases.Features.Basket.Responses;
using ECommerce.UseCases.Features.Basket.Specifications;
using Microsoft.Extensions.Options;

namespace ECommerce.UseCases.Common.Services;

public sealed class BasketResponseBuilder(
    IReadRepository<Product> productRepository,
    IExchangeRateService exchangeRateService,
    IOptions<CurrencySettings> currencyOptions)
    : IBasketResponseBuilder
{
    public async Task<Result<BasketResponse>> BuildAsync(
        Basket basket,
        bool isGuest,
        string? requestedCurrency,
        CancellationToken cancellationToken = default)
    {
        var settings = currencyOptions.Value;

        var currencyResult = CurrencySelectionResolver.Resolve(
            requestedCurrency,
            settings);

        if (currencyResult.IsFailure)
            return Result<BasketResponse>.Failure(currencyResult.Error!);

        var currency = currencyResult.Value.Trim().ToLowerInvariant();
        var baseCurrency = settings.BaseCurrency.Trim().ToLowerInvariant();

        var productIds = basket.Items
            .Select(item => item.ProductId)
            .Distinct()
            .ToList();

        var products = productIds.Count == 0
            ? []
            : await productRepository.ListAsync(
                new ProductsListByProductIdsWithStockForBasketSpecification(
                    productIds),
                cancellationToken);

        var productsById = products.ToDictionary(product => product.Id);


        var needsExchangeRate =
            !string.Equals(
                currency,
                baseCurrency,
                StringComparison.OrdinalIgnoreCase)
            && basket.Items.Any(item =>
                productsById.TryGetValue(item.ProductId, out var product)
                && product.GetExplicitPrice(currency) is null);

        decimal exchangeRate = 1m;

        if (needsExchangeRate)
        {
            var quoteResult = await exchangeRateService.GetRateAsync(
                baseCurrency,
                currency,
                cancellationToken);

            if (quoteResult.IsFailure)
                return Result<BasketResponse>.Failure(quoteResult.Error!);

            exchangeRate = quoteResult.Value.Rate;

            if (exchangeRate <= 0m)
                return Result<BasketResponse>.Failure(PricingErrors.InvalidExchangeRate);
        }

        var responseItems = new List<BasketItemResponse>(basket.Items.Count);

        foreach (var item in basket.Items)
        {
            if (!productsById.TryGetValue(item.ProductId, out var product))
            {
                responseItems.Add(new BasketItemResponse(
                    item.ProductId,
                    item.ProductName,
                    item.PictureUrl,
                    UnitPrice: null,
                    item.Quantity,
                    LineTotal: null,
                    AvailableStock: null,
                    IsAvailable: false));

                continue;
            }

            var priceResult = CurrencyPriceResolver.Resolve(
                product,
                currency,
                baseCurrency,
                exchangeRate);

            if (priceResult.IsFailure)
                return Result<BasketResponse>.Failure(priceResult.Error!);

            var unitPrice = priceResult.Value;

            var availableStock = product.Stock?.Quantity ?? 0;

            var lineTotal = unitPrice * item.Quantity;

            responseItems.Add(new BasketItemResponse(
                product.Id,
                product.Name,
                product.MainPictureUrl,
                unitPrice,
                item.Quantity,
                lineTotal,
                availableStock,
                IsAvailable: availableStock >= item.Quantity));
        }

        var subTotal = responseItems.Sum(item => item.LineTotal ?? 0m);

        var hasUnavailableItems = responseItems.Any(item => !item.IsAvailable);

        var response = new BasketResponse(
            basket.BuyerId,
            currency,
            responseItems,
            basket.TotalItems,
            subTotal,
            hasUnavailableItems,
            isGuest);

        return Result<BasketResponse>.Success(response);
    }
}