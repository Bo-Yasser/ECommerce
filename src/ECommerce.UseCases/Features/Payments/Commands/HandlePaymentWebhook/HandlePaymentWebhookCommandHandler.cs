using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.OrderAggregate;
using ECommerce.Domain.Entities.PaymentAggregate;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Enums;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Common.Utilities;
using ECommerce.UseCases.Common.Validations;
using ECommerce.UseCases.Features.Payments.Models;
using ECommerce.UseCases.Features.Payments.Specifications;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ECommerce.UseCases.Features.Payments.Commands.HandlePaymentWebhook;

/// <summary>
/// 1. get parser by provider
/// 2. parse and verify the webhook payload using the webhook signature
/// 3. check if the event has already been processed, if yes return success
/// 4. get the order with the related payment attempt by (PaymentAttemptId or PaymentReference) + PaymentProvider
/// 5. get the payment gateway by provider
/// 6. get the payment gateway info by PaymentReference and validate it against the payment attempt
/// 7. apply the payment gateway event to the payment attempt and order
/// 8. create a new ProcessedPaymentEvent and save it to the database
/// 9. save the changes to the database
/// </summary>
public sealed class HandlePaymentWebhookCommandHandler(
    IEnumerable<IPaymentWebhookParser> webhookParsers,
    IEnumerable<IPaymentGateway> paymentGateways,
    IRepository<ProcessedPaymentEvent> paymentEventsRepository,
    IRepository<Order> ordersRepository,
    IUnitOfWork unitOfWork,
    ILogger<HandlePaymentWebhookCommandHandler> logger)
    : IRequestHandler<HandlePaymentWebhookCommand, Result>
{
    public async Task<Result> Handle(HandlePaymentWebhookCommand request, CancellationToken cancellationToken)
    {
        var parser = PaymentsHelper.FindParser(webhookParsers, request.Provider);
        if (parser is null)
            return Result.Failure(PaymentErrors.UnsupportedPaymentProvider);

        var parseResult = parser.ParseAndVerify(request.Request);

        if (parseResult.IsFailure)
            return Result.Failure(parseResult.Error!);

        var webhookEvent = parseResult.Value;

        if (webhookEvent.Type == PaymentWebhookEventType.Unsupported)
            return Result.Success();

        if (string.IsNullOrWhiteSpace(webhookEvent.EventId) ||
            string.IsNullOrWhiteSpace(webhookEvent.PaymentReference))
        {
            return Result.Failure(PaymentErrors.InvalidWebhookPayload);
        }

        // Duplicate delivery the event was already committed
        var alreadyProcessed = await paymentEventsRepository.AnyAsync(
            new PaymentEventForProviderByEventIdSpecification(parser.Provider, webhookEvent.EventId),
            cancellationToken);

        if (alreadyProcessed)
            return Result.Success();

        var order = await ordersRepository.FirstOrDefaultAsync(
            new OrderWithPaymentAttemptSpecification(
                parser.Provider,
                webhookEvent.PaymentReference,
                webhookEvent.PaymentAttemptId),
            cancellationToken);

        if(order is null)
            return Result.Failure(OrderErrors.NotFound);

        PaymentAttempt? paymentAttempt;

        if (webhookEvent.PaymentAttemptId is Guid attemptId &&
            attemptId != Guid.Empty)
        {
            paymentAttempt = order.PaymentAttempts.FirstOrDefault(
                pa => pa.Id == attemptId &&
                      pa.PaymentProvider == parser.Provider);

            if (paymentAttempt is null)
                return Result.Failure(PaymentErrors.PaymentAttemptNotFound);

            if (paymentAttempt.PaymentReference is not null &&
                !string.Equals(
                    paymentAttempt.PaymentReference,
                    webhookEvent.PaymentReference,
                    StringComparison.Ordinal))
            {
                return Result.Failure(PaymentErrors.ReferenceMismatch);
            }
        }
        else
        {
            paymentAttempt = order.PaymentAttempts.FirstOrDefault(
                pa => pa.PaymentProvider == parser.Provider &&
                      pa.PaymentReference == webhookEvent.PaymentReference);

            if (paymentAttempt is null)
                return Result.Failure(PaymentErrors.PaymentAttemptNotFound);
        }

        if (paymentAttempt is null)
        {
            logger.LogError(
                "Payment attempt not found. Provider: {Provider}, Reference: {Reference}, AttemptId: {AttemptId}",
                parser.Provider,
                webhookEvent.PaymentReference,
                webhookEvent.PaymentAttemptId);

            return Result.Failure(PaymentErrors.PaymentAttemptNotFound);
        }

        var gateway = PaymentsHelper.FindGateway(paymentGateways, parser.Provider);
        if (gateway is null)
            return Result.Failure(PaymentErrors.UnsupportedPaymentProvider);


        var paymentResult = await gateway.GetPaymentAsync(
            webhookEvent.PaymentReference,
            cancellationToken);

        if (paymentResult.IsFailure)
            return Result.Failure(paymentResult.Error!);

        var payment = paymentResult.Value;

        var applyResult = PaymentsHelper.ApplyGatewayPayment(
            order,
            paymentAttempt,
            payment);

        if (applyResult.IsFailure)
            return applyResult;

        if (order.OrderStatus == OrderStatus.Cancelled &&
            payment.Status == PaymentGatewayStatus.Succeeded)
        {
            logger.LogCritical(
                """
                Payment succeeded after order cancellation. OrderId: {OrderId},
                AttemptId: {AttemptId}, Provider: {Provider}, 
                Reference: {Reference}. Manual financial reconciliation is required.
                """,
                order.Id,
                paymentAttempt.Id,
                parser.Provider,
                payment.PaymentReference);
        }

        var paymentEventResult = ProcessedPaymentEvent.Create(
            Guid.NewGuid(),
            parser.Provider,
            webhookEvent.EventId,
            webhookEvent.Type.ToString(),
            webhookEvent.PaymentReference);

        if(paymentEventResult.IsFailure)
            return Result.Failure(paymentEventResult.Error!);

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            paymentEventsRepository.Add(paymentEventResult.Value);
            await unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result.Success();
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}