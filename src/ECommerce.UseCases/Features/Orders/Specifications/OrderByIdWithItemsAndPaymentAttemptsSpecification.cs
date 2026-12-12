using ECommerce.Domain.Entities.OrderAggregate;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Features.Orders.Specifications;

public sealed class OrderByIdWithItemsAndPaymentAttemptsSpecification : Specification<Order>
{
    public OrderByIdWithItemsAndPaymentAttemptsSpecification(Guid orderId, Guid? userId = null, bool asTracking = true)
    {
        var query = Query;

        query
            .Where(o => o.Id == orderId)
            .Include(o => o.Items)
            .Include(o => o.PaymentAttempts);

        if (userId.HasValue)
            query.Where(o => o.UserId == userId);

        if (asTracking)
            query.AsTracking();
    }
}