
namespace ECommerce.UseCases.Common.Models;

public sealed record PaymentGatewayRequest(
    Guid OrderId,
    Guid PaymentAttemptId,
    long AmountInSmallestUnit,
    string Currency,
    string IdempotencyKey);