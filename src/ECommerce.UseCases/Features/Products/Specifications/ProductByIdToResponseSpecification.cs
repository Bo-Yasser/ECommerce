using ECommerce.Domain.Entities.ProductAggregate;
using ECommerce.UseCases.Features.Products.Responses;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Features.Products.Specifications;

public sealed class ProductByIdToResponseSpecification : Specification<Product, ProductResponse>
{
    public ProductByIdToResponseSpecification(
        Guid productId,
        string currency = "usd",
        string baseCurrency = "usd",
        decimal exchangeRate = 1m)
    {
        Query
            .Where(product => product.Id == productId)
            .Select(
                ProductPricingExpressions.ToResponse(
                    currency,
                    baseCurrency,
                    exchangeRate));
    }
}