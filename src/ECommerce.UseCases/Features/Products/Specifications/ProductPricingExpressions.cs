using System.Linq.Expressions;
using ECommerce.Domain.Entities.ProductAggregate;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Features.Products.Responses;

namespace ECommerce.UseCases.Features.Products.Specifications;

public static class ProductPricingExpressions
{
    public static Expression<Func<Product, decimal>> EffectivePrice(
        string currency,
        string baseCurrency,
        decimal exchangeRate)
    {
        if (string.Equals(
                currency,
                baseCurrency,
                StringComparison.OrdinalIgnoreCase))
        {
            return product => product.BasePriceUsd;
        }

        return product => product.PriceOverrides
            .Where(price => price.CurrencyCode == currency)
                .Select(price => (decimal?)price.Amount)
                .FirstOrDefault()
            ?? Math.Round(
                product.BasePriceUsd * exchangeRate,
                2);
    }

    public static Expression<Func<Product, ProductResponse>> ToResponse(
        string currency,
        string baseCurrency,
        decimal exchangeRate)
    {
        if (string.Equals(
                currency,
                baseCurrency,
                StringComparison.OrdinalIgnoreCase))
        {
            return product => new ProductResponse(
                product.Id,
                product.Sku,
                product.Name,
                product.Description,
                product.BasePriceUsd,
                currency,
                product.BasePriceUsd,
                product.PriceOverrides
                    .Select(price =>
                        new CurrencyPriceOverrideResponse(
                            price.CurrencyCode,
                            price.Amount))
                    .ToList(),

                product.MainPictureUrl,
                product.ProductType.Name,
                product.ProductBrand.Name,
                product.RowVersion,
                product.Stock.Quantity,
                product.Stock.Quantity > 0,
                product.Images
                    .OrderBy(i => i.DisplayOrder)
                    .Select(i => new ProductImageResponse(i.Id, i.Url, i.DisplayOrder))
                    .ToList());
        }

        return product => new ProductResponse(
            product.Id,
            product.Sku,
            product.Name,
            product.Description,

            product.PriceOverrides
                .Where(price =>
                    price.CurrencyCode == currency)
                .Select(price => (decimal?)price.Amount)
                .FirstOrDefault()
            ?? Math.Round(
                product.BasePriceUsd * exchangeRate,
                2),

            currency,

            product.BasePriceUsd,
            product.PriceOverrides
                .Select(price =>
                    new CurrencyPriceOverrideResponse(
                        price.CurrencyCode,
                        price.Amount))
                .ToList(),

            product.MainPictureUrl,
            product.ProductType.Name,
            product.ProductBrand.Name,
            product.RowVersion,
            product.Stock.Quantity,
            product.Stock.Quantity > 0,
            product.Images
                .OrderBy(i => i.DisplayOrder)
                .Select(i => new ProductImageResponse(i.Id, i.Url, i.DisplayOrder))
                .ToList());
    }
    public static Expression<Func<Product, object?>> EffectivePriceForSort(
        string currency,
        string baseCurrency,
        decimal exchangeRate)
    {
        var selector = EffectivePrice(
            currency,
            baseCurrency,
            exchangeRate);

        var convertedBody = Expression.Convert(
            selector.Body,
            typeof(object));

        return Expression.Lambda<Func<Product, object?>>(
            convertedBody,
            selector.Parameters);
    }
}