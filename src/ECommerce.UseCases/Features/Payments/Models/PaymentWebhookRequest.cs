namespace ECommerce.UseCases.Features.Payments.Models;

public sealed record PaymentWebhookRequest(
    string Payload,
    IReadOnlyDictionary<string, string> Headers);