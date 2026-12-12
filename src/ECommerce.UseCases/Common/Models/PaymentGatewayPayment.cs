using ECommerce.UseCases.Common.Enums;

namespace ECommerce.UseCases.Common.Models;
public sealed record PaymentGatewayPayment(
    string PaymentReference,
    PaymentGatewayStatus Status,
    long? Amount,
    long? AmountReceived,
    string? Currency,
    string? ClientSecret,
    string? RedirectUrl,
    string? PublicKey);
