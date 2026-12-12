using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.OrderAggregate;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Enums;
using ECommerce.UseCases.Common.Exceptions;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Common.Utilities;
using ECommerce.UseCases.Features.Payments.Responses;
using ECommerce.UseCases.Features.Payments.Specifications;
using MediatR;

namespace ECommerce.UseCases.Features.Payments.Commands.CreateOrderPayment;

public sealed class CreateOrderPaymentCommandHandler(
    ICurrentUserService currentUserService,
    IRepository<Order> ordersRepository,
    IUnitOfWork unitOfWork,
    IEnumerable<IPaymentGateway> paymentGateways)
    : IRequestHandler<CreateOrderPaymentCommand, Result<PaymentSessionResponse>>
{
    public async Task<Result<PaymentSessionResponse>> Handle(CreateOrderPaymentCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;

        if (userId is null)
            return Result<PaymentSessionResponse>.Failure(PaymentErrors.UnAuthorizedUser);

        if (request.OrderId == Guid.Empty)
            return Result<PaymentSessionResponse>.Failure(OrderErrors.InvalidId);

        if (string.IsNullOrWhiteSpace(request.PaymentProvider))
            return Result<PaymentSessionResponse>.Failure(PaymentErrors.InvalidProvider);

        var gateway = PaymentsHelper.FindGateway(paymentGateways, request.PaymentProvider);
        if (gateway is null)
            return Result<PaymentSessionResponse>.Failure(PaymentErrors.UnsupportedPaymentProvider);

        var order = await ordersRepository.FirstOrDefaultAsync(
            new OrderByIdWithPaymentAttemptsForUserSpecification(
                request.OrderId,
                userId.Value),
            cancellationToken);

        if (order is null)
            return Result<PaymentSessionResponse>.Failure(OrderErrors.NotFound);

        if (order.OrderStatus == OrderStatus.Cancelled)
            return Result<PaymentSessionResponse>.Failure(PaymentErrors.CannotPayCancelledOrder);

        if (order.OrderStatus != OrderStatus.Pending)
            return Result<PaymentSessionResponse>.Failure(PaymentErrors.OrderNotPayable);

        if (order.PaymentStatus == PaymentStatus.Succeeded || 
            order.PaymentAttempts.Any(x => x.Status == PaymentStatus.Succeeded))
            return Result<PaymentSessionResponse>.Failure(PaymentErrors.OrderAlreadyPaid);

        var currentAttempt = order.CurrentPaymentAttempt;

        // First payment attempt.
        if (currentAttempt is null)
        {
            return await CreateNewAttemptAsync(
                order,
                gateway,
                cancellationToken);
        }

        // Reuse the current attempt when the provider is unchanged.
        if (string.Equals(
                currentAttempt.PaymentProvider,
                gateway.Provider,
                StringComparison.OrdinalIgnoreCase))
        {
            return await ResumeCurrentAttemptAsync(
                order,
                currentAttempt,
                gateway,
                cancellationToken);
        }

        // Provider switch: resolve and close the old attempt first.
        return await SwitchProviderAsync(
            order,
            currentAttempt,
            gateway,
            cancellationToken);
    }

    // 1. create a new PaymentAttempt for the order
    // 2. build and validate the PaymentRequest for the gateway
    // 3. save chages to the database
    // 4. call the gateway to create a payment session
    // 5. CompleteAttemptAsync: Updates the local order and attempt state based on the payment gateway response and save changes if happened to the database
    // returns a Result<PaymentSessionResponse> indicating the success or failure of the operation
    private async Task<Result<PaymentSessionResponse>> CreateNewAttemptAsync(
        Order order,
        IPaymentGateway gateway,
        CancellationToken cancellationToken)
    {
        var attemptResult = order.StartPaymentAttempt(gateway.Provider);

        if (attemptResult.IsFailure)
            return Result<PaymentSessionResponse>.Failure(attemptResult.Error!);

        var attempt = attemptResult.Value;

        var paymentRequestResult = PaymentsHelper.BuildGatewayRequest(order, attempt);

        if (paymentRequestResult.IsFailure)
            return Result<PaymentSessionResponse>.Failure(paymentRequestResult.Error!);

        var saveResult = await PersistTrackedChangesAsync(cancellationToken);

        if (saveResult.IsFailure)
            return Result<PaymentSessionResponse>.Failure(saveResult.Error!);


        var paymentResult = await gateway.CreatePaymentAsync(
            paymentRequestResult.Value,
            cancellationToken);

        if (paymentResult.IsFailure)
            return Result<PaymentSessionResponse>.Failure(paymentResult.Error!);

        return await CompleteAttemptAsync(
            order,
            attempt,
            gateway,
            paymentResult.Value,
            createReplacementIfTerminal: false,
            cancellationToken);
    }

    // 1. ResolvePaymentAsync: get or create if PaymentAttempt.PaymentReference exists a payment session for the current attempt from the gateway
    // 2. CompleteAttemptAsync:
        // Updates the local order and attempt state based on the payment gateway response and save changes if happened to the database,
        // and create a replacement attempt if the current attempt is terminal and createReplacementIfTerminal is true
    private async Task<Result<PaymentSessionResponse>> ResumeCurrentAttemptAsync(
        Order order,
        PaymentAttempt attempt,
        IPaymentGateway gateway,
        CancellationToken cancellationToken)
    {
        var paymentResult = await PaymentsHelper.ResolvePaymentAsync(
            order,
            attempt,
            gateway,
            cancellationToken);

        if (paymentResult.IsFailure)
            return Result<PaymentSessionResponse>.Failure(paymentResult.Error!);

        return await CompleteAttemptAsync(
            order,
            attempt,
            gateway,
            paymentResult.Value,
            createReplacementIfTerminal: true,
            cancellationToken);
    }

    // 1. get the old payment gateway
    // 2. ResolvePaymentAsync: get or create old payment session for the current attempt from the old gateway
    // 3. ApplyGatewayPayment (old payment to old attempt): apply the old payment session to the old attempt
    // 4. PresistTrackedChangesAsync: save changes to the database
    // 5. check if the old payment session is succeeded or processing, if yes cannot create a new payment session
    // 6. check if old payment session is terminal (failed or cancelled), if yes create a new attempt with the new gateway
    // 7. in this point the old payment session is not terminal, so we should cancel it first in the old gateway
    // 8. ApplyGatewayPayment (cancelled payment to old attempt): apply the cancelled payment session to the old attempt
    // 9. PresistTrackedChangesAsync: save changes to the database
    // 10. check if the cancelled payment session is succeeded or processing, if yes cannot create a new payment session
    // 11. at this point the old payment session is cancelled successfully, so we can create a new attempt with the new gateway
    private async Task<Result<PaymentSessionResponse>> SwitchProviderAsync(
        Order order,
        PaymentAttempt oldAttempt,
        IPaymentGateway newGateway,
        CancellationToken cancellationToken)
    {
        var oldGateway = PaymentsHelper.FindGateway(paymentGateways, oldAttempt.PaymentProvider);
        if (oldGateway is null)
            return Result<PaymentSessionResponse>.Failure(PaymentErrors.UnsupportedPaymentProvider);

        // Resolve the real state of the previous provider session.
        var oldPaymentResult = await PaymentsHelper.ResolvePaymentAsync(
            order,
            oldAttempt,
            oldGateway,
            cancellationToken);

        if (oldPaymentResult.IsFailure)
            return Result<PaymentSessionResponse>.Failure(oldPaymentResult.Error!);

        var oldPayment = oldPaymentResult.Value;

        // Validate, attach the reference and synchronize the local state.
        var applyResult = PaymentsHelper.ApplyGatewayPayment(
            order,
            oldAttempt,
            oldPayment);

        if (applyResult.IsFailure)
            return Result<PaymentSessionResponse>.Failure(applyResult.Error!);

        // Persist the recovered reference and the provider's current state.
        var initialSaveResult = await PersistTrackedChangesAsync(cancellationToken);

        if (initialSaveResult.IsFailure)
            return Result<PaymentSessionResponse>.Failure(initialSaveResult.Error!);

        // A successful old payment means switching must stop.
        if (oldPayment.Status == PaymentGatewayStatus.Succeeded)
        {
            return Result<PaymentSessionResponse>.Success(
                MapResponse(order, oldAttempt, oldPayment));
        }

        // Do not switch while the old payment is being processed.
        if (oldPayment.Status == PaymentGatewayStatus.Processing)
            return Result<PaymentSessionResponse>.Failure(PaymentErrors.OrderPaymentProcessing);

        // Already terminal: no remote cancellation request is needed.
        if (oldPayment.Status is
            PaymentGatewayStatus.Failed or
            PaymentGatewayStatus.Cancelled)
        {
            return await CreateNewAttemptAsync(
                order,
                newGateway,
                cancellationToken);
        }

        // Only a pending or customer-action session should reach this point.
        if (oldPayment.Status is not (
            PaymentGatewayStatus.Pending or
            PaymentGatewayStatus.RequiresCustomerAction))
        {
            return Result<PaymentSessionResponse>.Failure(PaymentErrors.UnknownGatewayStatus);
        }

        // Ask the old provider to close its active session.
        var cancelResult = await oldGateway.CancelPaymentAsync(
            oldPayment.PaymentReference,
            cancellationToken);

        PaymentGatewayPayment paymentAfterCancellation;

        if (cancelResult.IsSuccess)
        {
            paymentAfterCancellation = cancelResult.Value;
        }
        else
        {
            // The cancellation may have succeeded remotely even if its response was lost.
            var latestPaymentResult = await oldGateway.GetPaymentAsync(
                oldPayment.PaymentReference,
                cancellationToken);

            if (latestPaymentResult.IsFailure)
                return Result<PaymentSessionResponse>.Failure(latestPaymentResult.Error!);

            paymentAfterCancellation = latestPaymentResult.Value;
        }

        // Revalidate the state returned after cancellation.
        var cancellationApplyResult = PaymentsHelper.ApplyGatewayPayment(
            order,
            oldAttempt,
            paymentAfterCancellation);

        if (cancellationApplyResult.IsFailure)
            return Result<PaymentSessionResponse>.Failure(cancellationApplyResult.Error!);

        var cancellationSaveResult = await PersistTrackedChangesAsync(cancellationToken);

        if (cancellationSaveResult.IsFailure)
            return Result<PaymentSessionResponse>.Failure(cancellationSaveResult.Error!);

        // Cancellation may race with successful payment.
        if (paymentAfterCancellation.Status == PaymentGatewayStatus.Succeeded)
        {
            return Result<PaymentSessionResponse>.Success(
                MapResponse(order, oldAttempt, paymentAfterCancellation));
        }

        if (paymentAfterCancellation.Status == PaymentGatewayStatus.Processing)
            return Result<PaymentSessionResponse>.Failure(PaymentErrors.OrderPaymentProcessing);

        // No new provider attempt unless the previous session is terminal.
        if (paymentAfterCancellation.Status is not (
            PaymentGatewayStatus.Cancelled or
            PaymentGatewayStatus.Failed))
        {
            return Result<PaymentSessionResponse>.Failure(PaymentErrors.CancellationNotConfirmed);
        }

        // The old attempt is now confirmed terminal.
        return await CreateNewAttemptAsync(
            order,
            newGateway,
            cancellationToken);
    }

    // 1. ApplyGatewayPayment: Updates the local order and attempt state based on the payment information received from the gateway
        // this step is important also for terminal payment attempts because we should apply the terminal payment attempt to the database
    // 2: PersistTrackedChangesAsync Saves the changes made to the order and attempt state to the database
    // 3 (conditional): CreateNewAttemptAsync if the previous payment attempt is terminal
    // returns a Result<PaymentSessionResponse> indicating the success or failure of the operation
    private async Task<Result<PaymentSessionResponse>> CompleteAttemptAsync(
        Order order,
        PaymentAttempt attempt,
        IPaymentGateway gateway,
        PaymentGatewayPayment payment,
        bool createReplacementIfTerminal,
        CancellationToken cancellationToken)
    {
        var applyResult = PaymentsHelper.ApplyGatewayPayment(
            order,
            attempt,
            payment);

        if (applyResult.IsFailure)
            return Result<PaymentSessionResponse>.Failure(applyResult.Error!);

        var saveResult = await PersistTrackedChangesAsync(cancellationToken);
        if (saveResult.IsFailure)
            return Result<PaymentSessionResponse>.Failure(saveResult.Error!);

        if (createReplacementIfTerminal &&
            payment.Status is
                PaymentGatewayStatus.Failed or
                PaymentGatewayStatus.Cancelled)
        {
            return await CreateNewAttemptAsync(
                order,
                gateway,
                cancellationToken);
        }

        return Result<PaymentSessionResponse>.Success(
            MapResponse(order, attempt, payment));
    }

    private static PaymentSessionResponse MapResponse(
        Order order,
        PaymentAttempt attempt,
        PaymentGatewayPayment payment)
    {
        return new PaymentSessionResponse(
            OrderId: order.Id,
            PaymentAttemptId: attempt.Id,
            PaymentProvider: attempt.PaymentProvider,
            PaymentReference: payment.PaymentReference,
            Status: payment.Status,
            ClientSecret: payment.ClientSecret,
            RedirectUrl: payment.RedirectUrl,
            PublicKey: payment.PublicKey);
    }
    private async Task<Result> PersistTrackedChangesAsync(CancellationToken cancellationToken)
    {
        await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            await unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result.Success();
        }
        catch (ConcurrencyConflictException)
        {
            return Result.Failure(OrderErrors.ConcurrencyConflict);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
