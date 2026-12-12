using ECommerce.Domain.Entities;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Features.Products.Specifications;
public sealed class ProductWithImagesByIdSpecification : Specification<Product>
{
    public ProductWithImagesByIdSpecification(Guid id)
        => Query
            .Where(p => p.Id == id)
            .Include(p => p.Images)
            .AsTracking();
}
