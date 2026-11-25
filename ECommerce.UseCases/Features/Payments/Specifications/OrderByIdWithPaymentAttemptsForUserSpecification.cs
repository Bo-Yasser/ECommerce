using ECommerce.Domain.Entities.OrderAggregate;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Features.Payments.Specifications;

public sealed class OrderByIdWithPaymentAttemptsForUserSpecification : Specification<Order>
{
    public OrderByIdWithPaymentAttemptsForUserSpecification(Guid id, Guid userId)
    {
        Query
            .Where(o => o.Id == id && o.UserId == userId)
            .Include(o => o.PaymentAttempts)
            .AsTracking();

    }
}
