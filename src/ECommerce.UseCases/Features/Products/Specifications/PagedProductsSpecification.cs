using ECommerce.Domain.Entities.ProductAggregate;
using ECommerce.UseCases.Features.Products.Enums;
using ECommerce.UseCases.Features.Products.Models;
using ECommerce.UseCases.Features.Products.Responses;
using ECommerce.UseCases.Specifications;
using System.Linq.Expressions;

namespace ECommerce.UseCases.Features.Products.Specifications;

public sealed class PagedProductsSpecification
    : Specification<Product, ProductResponse>
{
    public PagedProductsSpecification(
        ProductFilters? filters = null,
        ProductSortField sortBy = ProductSortField.Name,
        bool sortDescending = false,
        int? pageNumber = null,
        int? pageSize = null,
        string currency = "usd",
        string baseCurrency = "usd",
        decimal exchangeRate = 1m)
    {
        var query = Query;

        query = query.ApplyFilters(filters);

        var priceExpression = ProductPricingExpressions.EffectivePriceForSort(
            currency,
            baseCurrency,
            exchangeRate);

        ApplySort(
            query,
            sortBy,
            sortDescending,
            priceExpression);

        if (pageNumber.HasValue && pageSize.HasValue)
        {
            var skip = (pageNumber.Value - 1) * pageSize.Value;

            query
                .Skip(skip)
                .Take(pageSize.Value);
        }

        query.Select(
            ProductPricingExpressions.ToResponse(
                currency,
                baseCurrency,
                exchangeRate));
    }

    private static void ApplySort(
        ISpecificationBuilder<Product, ProductResponse> query,
        ProductSortField sortBy,
        bool sortDescending,
        Expression<Func<Product, object?>> priceExpression)
    {
        switch (sortBy)
        {
            case ProductSortField.Name:
                if (sortDescending)
                {
                    query.OrderByDescending(p => p.Name)
                        .ThenByDescending(p => p.CreatedAt)
                        .ThenByDescending(p => p.Id);
                }
                else
                {
                    query.OrderBy(p => p.Name)
                        .ThenBy(p => p.CreatedAt)
                        .ThenBy(p => p.Id);
                }
                break;

            case ProductSortField.Price:
                if (sortDescending)
                {
                    query.OrderByDescending(priceExpression)
                        .ThenByDescending(p => p.CreatedAt)
                        .ThenByDescending(p => p.Id);
                }
                else
                {
                    query.OrderBy(priceExpression)
                        .ThenBy(p => p.CreatedAt)
                        .ThenBy(p => p.Id);
                }
                break;

            case ProductSortField.Brand:
                if (sortDescending)
                {
                    query.OrderByDescending(p => p.ProductBrand.Name)
                        .ThenByDescending(p => p.CreatedAt)
                        .ThenByDescending(p => p.Id);
                }
                else
                {
                    query.OrderBy(p => p.ProductBrand.Name)
                        .ThenBy(p => p.CreatedAt)
                        .ThenBy(p => p.Id);
                }
                break;

            case ProductSortField.Type:
                if (sortDescending)
                {
                    query.OrderByDescending(p => p.ProductType.Name)
                        .ThenByDescending(p => p.CreatedAt)
                        .ThenByDescending(p => p.Id);
                }
                else
                {
                    query.OrderBy(p => p.ProductType.Name)
                        .ThenBy(p => p.CreatedAt)
                        .ThenBy(p => p.Id);
                }
                break;

            case ProductSortField.CreatedAt:
                if (sortDescending)
                {
                    query.OrderByDescending(p => p.CreatedAt)
                        .ThenByDescending(p => p.Id);
                }
                else
                {
                    query.OrderBy(p => p.CreatedAt)
                        .ThenBy(p => p.Id);
                }
                break;
        }
    }
}