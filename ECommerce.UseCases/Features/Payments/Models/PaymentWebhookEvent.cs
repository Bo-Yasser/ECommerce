namespace ECommerce.UseCases.Features.Payments.Models;

public sealed record PaymentWebhookEvent(
    string Provider,
    string EventId,
    PaymentWebhookEventType Type,
    string? PaymentReference,
    Guid? PaymentAttemptId = null);
public enum PaymentWebhookEventType
{
    PaymentSucceeded,
    PaymentFailed,
    PaymentProcessing,
    PaymentCancelled,
    Unsupported
}