using ECommerce.Domain.Entities.OrderAggregate;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Features.Payments.Specifications;

public sealed class OrderWithPaymentAttemptSpecification : Specification<Order>
{
    public OrderWithPaymentAttemptSpecification(string paymentProvider, string paymentReference, Guid? paymentAttemptId = null)
    {
        var query = Query;

        if (paymentAttemptId is Guid attemptId &&
            attemptId != Guid.Empty)
        {
            query.Where(o => o.PaymentAttempts.Any(
                pa => pa.Id == attemptId && pa.PaymentProvider == paymentProvider));
        }
        else
        {
            query.Where(o => o.PaymentAttempts.Any(
                pa => pa.PaymentProvider == paymentProvider && pa.PaymentReference == paymentReference));

        }

        query
            .Include(o => o.PaymentAttempts)
            .AsTracking();
    }

}
