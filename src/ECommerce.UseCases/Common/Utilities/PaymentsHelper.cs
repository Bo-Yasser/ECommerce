using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.OrderAggregate;
using ECommerce.Domain.Enums;
using ECommerce.UseCases.Common.Enums;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Common.Validations;

namespace ECommerce.UseCases.Common.Utilities;

public static class PaymentsHelper
{
    // 1. Validate PaymentAttempt with PaymentGatewayPayment response
    // 2. Attach PaymentReference to the order PaymentAttempt
    // 3. Apply PaymentStatus to PaymentAttempt and the order if can be applied
    public static Result ApplyGatewayPayment(
        Order order,
        PaymentAttempt attempt,
        PaymentGatewayPayment payment)
    {
        var validationResult = PaymentGatewayPaymentValidation.Validate(
            attempt,
            payment);

        if (validationResult.IsFailure)
            return Result.Failure(validationResult.Error!);

        PaymentStatus? targetStatus = payment.Status switch
        {
            PaymentGatewayStatus.Pending or
            PaymentGatewayStatus.RequiresCustomerAction
                => PaymentStatus.Pending,

            PaymentGatewayStatus.Processing
                => PaymentStatus.Processing,

            PaymentGatewayStatus.Succeeded
                => PaymentStatus.Succeeded,

            PaymentGatewayStatus.Failed
                => PaymentStatus.Failed,

            PaymentGatewayStatus.Cancelled
                => PaymentStatus.Cancelled,

            _ => null
        };

        return order.ApplyPaymentUpdate(
            attempt.Id,
            attempt.PaymentProvider,
            payment.PaymentReference,
            targetStatus);
    }

    // 1. If PaymentAttempt.PaymentReference not null, Get the PaymentGateway session 
    // 2. If PaymentAttempt.PaymentReference null, Create a new payment session for the same payment attempt 
    public static async Task<Result<PaymentGatewayPayment>> ResolvePaymentAsync(
        Order order,
        PaymentAttempt attempt,
        IPaymentGateway gateway,
        CancellationToken cancellationToken)
    {
        if (attempt.PaymentReference is not null)
        {
            return await gateway.GetPaymentAsync(
                attempt.PaymentReference,
                cancellationToken);
        }

        var paymentRequestResult = BuildGatewayRequest(order, attempt);

        if (paymentRequestResult.IsFailure)
            return Result<PaymentGatewayPayment>.Failure(paymentRequestResult.Error!);

        return await gateway.CreatePaymentAsync(
            paymentRequestResult.Value,
            cancellationToken);
    }

    public static Result<PaymentGatewayRequest> BuildGatewayRequest(
        Order order,
        PaymentAttempt attempt)
    {
        var amountResult = CurrencyMinorUnitConverter.ToMinorUnits(
            attempt.Amount,
            attempt.Currency);

        if (amountResult.IsFailure)
            return Result<PaymentGatewayRequest>.Failure(PaymentErrors.InvalidMinorUnitAmount);

        return Result<PaymentGatewayRequest>.Success(
            new PaymentGatewayRequest(
                OrderId: order.Id,
                PaymentAttemptId: attempt.Id,
                AmountInSmallestUnit: amountResult.Value,
                Currency: attempt.Currency,
                IdempotencyKey: $"payment_attempt_create_{attempt.Id:N}"));
    }

    public static IPaymentGateway? FindGateway(
        IEnumerable<IPaymentGateway> paymentGateways,
        string provider)
    {
        return paymentGateways.FirstOrDefault(
            x => string.Equals(
                x.Provider,
                provider.Trim(),
                StringComparison.OrdinalIgnoreCase));
    }

    public static IPaymentWebhookParser? FindParser(
        IEnumerable<IPaymentWebhookParser> webhookParsers,
        string provider)
    {
        return webhookParsers.FirstOrDefault(
            x => string.Equals(
                x.Provider,
                provider.Trim(),
                StringComparison.OrdinalIgnoreCase));
    }

}
