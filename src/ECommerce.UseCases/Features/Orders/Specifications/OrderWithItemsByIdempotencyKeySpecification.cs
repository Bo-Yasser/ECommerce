using ECommerce.Domain.Entities.OrderAggregate;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Features.Orders.Specifications;

public sealed class OrderWithItemsByIdempotencyKeySpecification : Specification<Order>
{
    public OrderWithItemsByIdempotencyKeySpecification(Guid userId, string idempotencyKey)
    {
        Query
            .Where(o => o.UserId == userId && o.IdempotencyKey == idempotencyKey)
            .Include(o => o.Items);
    }
}
