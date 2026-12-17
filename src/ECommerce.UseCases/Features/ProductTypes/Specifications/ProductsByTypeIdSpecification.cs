using ECommerce.Domain.Entities.ProductAggregate;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Features.ProductTypes.Specifications;
public sealed class ProductsByTypeIdSpecification : Specification<Product>
{
    public ProductsByTypeIdSpecification(Guid typeId)
        => Query.Where(p => p.ProductTypeId == typeId);
}