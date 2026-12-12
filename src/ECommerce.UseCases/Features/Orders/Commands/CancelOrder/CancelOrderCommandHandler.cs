using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.OrderAggregate;
using ECommerce.Domain.Entities.StockAggregate;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Enums;
using ECommerce.UseCases.Common.Exceptions;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Utilities;
using ECommerce.UseCases.Features.Orders.Specifications;
using ECommerce.UseCases.Features.Payments.Responses;
using MediatR;

namespace ECommerce.UseCases.Features.Orders.Commands.CancelOrder;

public sealed class CancelOrderCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    IRepository<Order> ordersRepository,
    IRepository<Stock> stocksRepository,
    IEnumerable<IPaymentGateway> paymentGateways)
    : IRequestHandler<CancelOrderCommand, Result>
{
    public async Task<Result> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;

        if (userId is null)
            return Result.Failure(OrderErrors.TokenMissing);

        var order = await ordersRepository.FirstOrDefaultAsync(
            new OrderByIdWithItemsAndPaymentAttemptsSpecification(request.OrderId, userId.Value),
            cancellationToken);

        if (order is null)
            return Result.Failure(OrderErrors.NotFound);

        if (!request.RowVersion.SequenceEqual(order.RowVersion))
            return Result.Failure(OrderErrors.ConcurrencyConflict);

        if (order.OrderStatus != OrderStatus.Pending)
            return Result.Failure(OrderErrors.CannotCancel);

        // close latest payment attempt first
        var paymentResult = await CloseCurrentPaymentAttemptAsync(
            order,
            cancellationToken);
        if (paymentResult.IsFailure)
            return Result.Failure(paymentResult.Error!);

        var canCancelResult = order.EnsureCanCancel();
        if (canCancelResult.IsFailure)
            return Result.Failure(canCancelResult.Error!);

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var stocks = await stocksRepository.ListAsync(
                new StocksListByOrderItemSpecification(order.Items),
                cancellationToken);

            if (stocks.Count != order.Items.Count)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure(OrderErrors.StockNotFound);
            }

            var stocksDictionary = stocks.ToDictionary(x => x.ProductId);

            foreach (var item in order.Items)
            {
                var stock = stocksDictionary[item.ProductId];

                var restoreResult = stock.Restore(
                    amount: item.Quantity,
                    type: StockTransactionType.OrderCancellation,
                    notes: "System Auto-Restoring for Order Cancellation",
                    referenceId: order.Id);

                if (restoreResult.IsFailure)
                {
                    await unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return Result.Failure(restoreResult.Error!);
                }
            }

            var cancelResult = order.Cancel();

            if (cancelResult.IsFailure)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure(cancelResult.Error!);
            }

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
    private async Task<Result> CloseCurrentPaymentAttemptAsync(Order order, CancellationToken cancellationToken)
    {
        var attempt = order.CurrentPaymentAttempt;

        if (attempt is null)
            return Result.Success();

        var gateway = PaymentsHelper.FindGateway(paymentGateways, attempt.PaymentProvider);
        if (gateway is null)
            return Result.Failure(PaymentErrors.UnsupportedPaymentProvider);

        // Recover the provider session if its reference was not saved.
        var paymentResult = await PaymentsHelper.ResolvePaymentAsync(
            order,
            attempt,
            gateway,
            cancellationToken);

        if (paymentResult.IsFailure)
            return Result.Failure(paymentResult.Error!);

        var payment = paymentResult.Value;

        var applyResult = PaymentsHelper.ApplyGatewayPayment(
            order,
            attempt,
            payment);

        if (applyResult.IsFailure)
            return Result.Failure(applyResult.Error!);

        if (payment.Status == PaymentGatewayStatus.Succeeded)
        {
            var saveResult = await PersistTrackedChangesAsync(cancellationToken);
            if (saveResult.IsFailure)
                return Result.Failure(saveResult.Error!);

            return Result.Failure(PaymentErrors.CannotCancelPaidOrder);
        }

        if (payment.Status == PaymentGatewayStatus.Processing)
        {
            var saveResult = await PersistTrackedChangesAsync(cancellationToken);
            if (saveResult.IsFailure)
                return Result.Failure(saveResult.Error!);
        }

        if (payment.Status is
            PaymentGatewayStatus.Pending or
            PaymentGatewayStatus.RequiresCustomerAction)
        {
            var cancelResult = await gateway.CancelPaymentAsync(
                payment.PaymentReference,
                cancellationToken);

            if (cancelResult.IsSuccess)
            {
                payment = cancelResult.Value;
            }
            else
            {
                var latestPaymentResult = await gateway.GetPaymentAsync(
                    payment.PaymentReference,
                    cancellationToken);

                if (latestPaymentResult.IsFailure)
                    return Result.Failure(latestPaymentResult.Error!);

                payment = latestPaymentResult.Value;
            }

            applyResult = PaymentsHelper.ApplyGatewayPayment(order, attempt, payment);

            if (applyResult.IsFailure)
                return Result.Failure(applyResult.Error!);

            if (payment.Status == PaymentGatewayStatus.Succeeded)
            {
                var saveResult = await PersistTrackedChangesAsync(cancellationToken);
                if (saveResult.IsFailure)
                    return Result.Failure(saveResult.Error!);
            }

            if (payment.Status == PaymentGatewayStatus.Processing)
            {
                var saveResult = await PersistTrackedChangesAsync(cancellationToken);
                if (saveResult.IsFailure)
                    return Result.Failure(saveResult.Error!);
            }

            if (payment.Status is not (
                PaymentGatewayStatus.Cancelled or
                PaymentGatewayStatus.Failed))
            {
                return Result.Failure(PaymentErrors.CannotCancelProcessingPayment);
            }
        }
        else if (payment.Status is not (
            PaymentGatewayStatus.Failed or
            PaymentGatewayStatus.Cancelled))
        {
            return Result.Failure(PaymentErrors.UnknownGatewayStatus);
        }

        return Result.Success();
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
