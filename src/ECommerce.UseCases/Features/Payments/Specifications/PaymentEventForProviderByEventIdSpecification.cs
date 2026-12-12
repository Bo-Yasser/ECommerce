using ECommerce.Domain.Entities.PaymentAggregate;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Features.Payments.Specifications;

public sealed class PaymentEventForProviderByEventIdSpecification : Specification<ProcessedPaymentEvent>
{
    public PaymentEventForProviderByEventIdSpecification(string provider, string eventId)
    {
        Query
            .Where(e => e.Provider == provider && e.EventId == eventId);    
    }
}
