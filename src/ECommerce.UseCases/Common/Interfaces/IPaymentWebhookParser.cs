using ECommerce.Domain.Common;
using ECommerce.UseCases.Features.Payments.Models;

namespace ECommerce.UseCases.Common.Interfaces;
public interface IPaymentWebhookParser
{
    string Provider { get; }
    Result<PaymentWebhookEvent> ParseAndVerify(PaymentWebhookRequest request);
}