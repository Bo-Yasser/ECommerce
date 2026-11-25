
using ECommerce.Domain.Common;
using ECommerce.UseCases.Common.Models;

namespace ECommerce.UseCases.Common.Interfaces;

public interface IPaymentGateway
{
    string Provider { get; }

    Task<Result<PaymentGatewayPayment>> CreatePaymentAsync(
        PaymentGatewayRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<PaymentGatewayPayment>> GetPaymentAsync(
        string paymentReference,
        CancellationToken cancellationToken = default);

    Task<Result<PaymentGatewayPayment>> CancelPaymentAsync(
        string paymentReference,
        CancellationToken cancellationToken = default);
}
