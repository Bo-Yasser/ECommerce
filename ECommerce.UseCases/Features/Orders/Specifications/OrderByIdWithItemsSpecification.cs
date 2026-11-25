using ECommerce.Domain.Entities.OrderAggregate;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Features.Orders.Specifications;

public sealed class OrderByIdWithItemsSpecification : Specification<Order>
{
    public OrderByIdWithItemsSpecification(Guid orderId, Guid? userId = null)
    {
        var query = Query;

        query
            .Where(o => o.Id == orderId)
            .Include(o => o.Items);

        if (userId.HasValue)
            query.Where(o => o.UserId == userId);

    }
}