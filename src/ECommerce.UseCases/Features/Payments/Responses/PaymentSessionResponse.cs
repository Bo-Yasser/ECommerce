using ECommerce.UseCases.Common.Enums;

namespace ECommerce.UseCases.Features.Payments.Responses;

public sealed record PaymentSessionResponse(
    Guid OrderId,
    Guid PaymentAttemptId,
    string PaymentProvider,
    string PaymentReference,
    PaymentGatewayStatus Status,
    string? ClientSecret,
    string? RedirectUrl,
    string? PublicKey);