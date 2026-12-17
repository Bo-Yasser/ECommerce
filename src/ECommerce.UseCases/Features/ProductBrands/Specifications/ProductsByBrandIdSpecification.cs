using ECommerce.Domain.Entities.ProductAggregate;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Features.ProductBrands.Specifications;

public sealed class ProductsByBrandIdSpecification : Specification<Product>
{
    public ProductsByBrandIdSpecification(Guid brandId)
        => Query.Where(p => p.ProductBrandId == brandId);
}