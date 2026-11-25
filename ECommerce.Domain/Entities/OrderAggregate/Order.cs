using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Enums;
using System.Net.NetworkInformation;

namespace ECommerce.Domain.Entities.OrderAggregate;

public sealed class Order : BaseEntity
{
    public const int MaxCurrencyLength = 3;
    public const int MaxIdempotencyKeyLength = 100;
    public const int MaxTrackingNumberLength = 100;
    public const int MaxCarrierLength = 100;


    private readonly List<OrderItem> _items = [];
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();
    public Guid UserId { get; private set; }
    public OrderStatus OrderStatus { get; private set; }
    public PaymentStatus PaymentStatus { get; private set; } = PaymentStatus.Pending;
    public Guid DeliveryMethodId { get; private set; }
    public OrderDeliveryMethod DeliveryMethod { get; private set; } = null!;
    public ShippingAddress ShippingAddress { get; private set; } = null!;
    public decimal SubTotal { get; private set; } // total without shipping cost
    public decimal ShippingCost { get; private set; }
    public decimal Total { get; private set; } // total with shipping cost
    public string Currency { get; private set; } = null!;
    public OrderExchangeRateSnapshot? ExchangeRateSnapshot { get; private set; }
    public DateTimeOffset? PaidAtUtc { get; private set; }
    public DateTimeOffset? ShippedAtUtc { get; private set; }
    public DateTimeOffset? DeliveredAtUtc { get; private set; }
    public string? Carrier { get; private set; }
    public string? TrackingNumber { get; private set; }

    private readonly List<PaymentAttempt> _paymentAttempts = [];
    public IReadOnlyList<PaymentAttempt> PaymentAttempts
        => _paymentAttempts.AsReadOnly();
    public PaymentAttempt? CurrentPaymentAttempt
        => _paymentAttempts
            .OrderByDescending(x => x.AttemptNumber)
            .FirstOrDefault();

    public int PaymentRevision { get; private set; }
    public string? IdempotencyKey { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    private Order() { }

    public static Result<Order> Create(
        Guid id,
        Guid userId,
        DeliveryMethod deliveryMethod,
        UserAddress userAddress,
        string currency,
        decimal resolvedDeliveryMethodPrice,
        OrderExchangeRateSnapshot? exchangeRateSnapshot = null,
        string? idempotencyKey = null)
    {
        var order = new Order()
        {
            OrderStatus = OrderStatus.Pending,
            PaymentStatus = PaymentStatus.Pending,
            IdempotencyKey = string.IsNullOrWhiteSpace(idempotencyKey) ? null : idempotencyKey.Trim(),
        };

        var idsResult = order.SetIdAndUserId(id, userId);
        if (idsResult.IsFailure)
            return Result<Order>.Failure(idsResult.Error!);

        var deliveryMethodResult = order.SetDeliveryMethod(deliveryMethod, resolvedDeliveryMethodPrice);
        if (deliveryMethodResult.IsFailure)
            return Result<Order>.Failure(deliveryMethodResult.Error!);

        var shippingAddressResult = order.SetShippingAddress(userAddress, userId);
        if (shippingAddressResult.IsFailure)
            return Result<Order>.Failure(shippingAddressResult.Error!);

        var setCurrencyResult = order.SetCurrency(currency);
        if (setCurrencyResult.IsFailure)
            return Result<Order>.Failure(setCurrencyResult.Error!);

        var exchangeRateResult = order.SetExchangeRateSnapshot(exchangeRateSnapshot);
        if (exchangeRateResult.IsFailure)
            return Result<Order>.Failure(exchangeRateResult.Error!);

        return Result<Order>.Success(order);
    }

    public Result AddItem(
        Guid productId,
        ProductItemOrdered itemOrdered,
        int quantity)
    {
        var canModifyResult = EnsureItemsCanBeModified();

        if (canModifyResult.IsFailure)
            return Result.Failure(canModifyResult.Error!);

        if (itemOrdered is null)
            return Result.Failure(OrderErrors.OrderItemProductRequired);

        var existingItem = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem is not null)
        {
            var increaseResult = existingItem.IncreaseQuantity(quantity);
            if (increaseResult.IsFailure)
                return Result.Failure(increaseResult.Error!);

            CalculateTotals();
            return Result.Success();
        }

        var orderItemResult = OrderItem.Create(Guid.NewGuid(), productId, itemOrdered, quantity);
        if (orderItemResult.IsFailure)
            return Result.Failure(orderItemResult.Error!);

        var item = orderItemResult.Value;

        item.SetOrderId(Id);
        _items.Add(item);

        CalculateTotals();

        return Result.Success();
    }

    public Result IncreaseItemQuantity(Guid productId, int quantity)
    {
        var canModifyResult = EnsureItemsCanBeModified();

        if (canModifyResult.IsFailure)
            return Result.Failure(canModifyResult.Error!);

        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null) return Result.Failure(OrderErrors.OrderItemNotFound);


        var increaseResult = item.IncreaseQuantity(quantity);
        if (increaseResult.IsFailure) return Result.Failure(increaseResult.Error!);

        CalculateTotals();
        return Result.Success();
    }


    public Result Cancel()
    {
        var canCancelResult = EnsureCanCancel();

        if (canCancelResult.IsFailure)
            return Result.Failure(canCancelResult.Error!);

        if (_paymentAttempts.Any(x => x.IsActive))
            return Result.Failure(PaymentErrors.ActiveAttemptMustBeCancelled);

        OrderStatus = OrderStatus.Cancelled;
        PaymentStatus = PaymentStatus.Cancelled;

        return Result.Success();
    }

    public Result Process()
    {
        if (OrderStatus != OrderStatus.Pending)
            return Result.Failure(OrderErrors.CannotProcess);

        if (PaymentStatus != PaymentStatus.Succeeded)
            return Result.Failure(PaymentErrors.PaymentRequiredToProcessOrder);

        OrderStatus = OrderStatus.Processing;

        return Result.Success();
    }

    public Result Deliver()
    {
        if (OrderStatus != OrderStatus.Shipped)
            return Result.Failure(OrderErrors.CannotDeliver);

        OrderStatus = OrderStatus.Delivered;
        DeliveredAtUtc = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    public Result Ship(string carrier, string trackingNumber)
    {
        if (OrderStatus != OrderStatus.Processing)
            return Result.Failure(OrderErrors.CannotShip);

        var shipmentResult = SetShipmentDetails(carrier, trackingNumber);
        if (shipmentResult.IsFailure)
            return shipmentResult;

        OrderStatus = OrderStatus.Shipped;
        ShippedAtUtc = DateTimeOffset.UtcNow;

        return Result.Success();
    }

    /// <summary>
    /// Mark the payment as paid. with set PaidAtUtc and PaymentStatus to PaymentStatus.Succeeded
    /// 1. Must have a matching payment intent id
    /// 2. Cannot succeed an order with PaymentStatus.Succeeded this is to prevent a race condition where the payment intent is marked as succeeded after it has been marked as succeeded before 
    ///    also cannot change the PaidAtUtc if it has already been set
    /// 3. OrderStatus.Cancelled or PaymentStatus.Cancelled cannot be marked as paid
    /// </summary>
    public Result MarkAsPaid(
        Guid paymentAttemptId,
        string paymentProvider,
        string paymentReference)
    {
        return UpdatePaymentAttempt(
            paymentAttemptId,
            paymentProvider,
            paymentReference,
            static attempt => attempt.MarkSucceeded());
    }


    /// <summary>
    /// Mark the payment as processing
    /// 1. Must have a matching payment intent id
    /// 2. Cannot process an order with PaymentStatus.Succeeded or PaymentStatus.Cancelled this is to prevent a race condition where the payment intent is marked as failed after it has been marked as succeeded or cancelled
    /// 3. OrderStatus.Cancelled is idempotent return success if already cancelled this is to prevent a race condition where the payment intent is marked as processing after it has been marked as cancelled
    /// </summary>
    public Result MarkPaymentProcessing(
        Guid paymentAttemptId,
        string paymentProvider,
        string paymentReference)
    {
        return UpdatePaymentAttempt(
            paymentAttemptId,
            paymentProvider,
            paymentReference,
            static attempt => attempt.MarkProcessing());
    }

    /// <summary>
    /// Mark the payment as failed
    /// 1. Must have a matching payment intent id
    /// 2. Cannot fail an order with PaymentStatus.Succeeded or PaymentStatus.Cancelled this is to prevent a race condition where the payment intent is marked as failed after it has been marked as succeeded or cancelled
    /// 3. OrderStatus.Cancelled is idempotent return success if already cancelled this is to prevent a race condition where the payment intent is marked as failed after it has been marked as cancelled
    /// </summary>
    public Result MarkPaymentFailed(
        Guid paymentAttemptId,
        string paymentProvider,
        string paymentReference)
    {
        return UpdatePaymentAttempt(
            paymentAttemptId,
            paymentProvider,
            paymentReference,
            static attempt => attempt.MarkFailed());
    }

    /// <summary>
    /// Mark the payment as cancelled
    /// 1. Must have a matching payment reference id
    /// 2. Cannot cancel an order with PaymentStatus.Succeeded
    /// 3. PaymentStatus.Cancelled is idempotent return success if already cancelled
    /// </summary>
    public Result MarkPaymentCancelled(
        Guid paymentAttemptId,
        string paymentProvider,
        string paymentReference)
    {
        return UpdatePaymentAttempt(
            paymentAttemptId,
            paymentProvider,
            paymentReference,
            static attempt => attempt.MarkCancelled());
    }

    public Result MarkPaymentPending(
        Guid paymentAttemptId,
        string paymentProvider,
        string paymentReference)
    {
        return UpdatePaymentAttempt(
            paymentAttemptId,
            paymentProvider,
            paymentReference,
            static attempt => attempt.MarkPending());
    }

    /// <summary>
    /// Attach PaymentReference and PaymentProvider when create order before any payments, cannot attach a different PaymentReference or PaymentProvider to an existing order
    /// </summary>
    public Result AttachPaymentReference(
        Guid paymentAttemptId,
        string paymentReference)
    {
        var attempt = _paymentAttempts.FirstOrDefault(x => x.Id == paymentAttemptId);

        if (attempt is null)
            return Result.Failure(PaymentErrors.PaymentAttemptNotFound);

        TouchPaymentRevision();

        return attempt.AttachPaymentReference(paymentReference);
    }

    public Result<PaymentAttempt> StartPaymentAttempt(string paymentProvider)
    {
        if (OrderStatus == OrderStatus.Cancelled)
            return Result<PaymentAttempt>.Failure(PaymentErrors.CannotPayCancelledOrder);

        if (OrderStatus != OrderStatus.Pending)
            return Result<PaymentAttempt>.Failure(PaymentErrors.OrderNotPayable);

        if (PaymentStatus == PaymentStatus.Succeeded ||
            _paymentAttempts.Any(x => x.Status == PaymentStatus.Succeeded))
        {
            return Result<PaymentAttempt>.Failure(PaymentErrors.OrderAlreadyPaid);
        }

        if (PaymentStatus == PaymentStatus.Processing)
            return Result<PaymentAttempt>.Failure(PaymentErrors.OrderPaymentProcessing);

        if (_paymentAttempts.Any(x => x.IsActive))
            return Result<PaymentAttempt>.Failure(PaymentErrors.ActiveAttemptExists);

        var nextAttemptNumber = _paymentAttempts.Count == 0
            ? 1
            : _paymentAttempts.Max(x => x.AttemptNumber) + 1;

        var attemptResult = PaymentAttempt.Create(
            Id,
            nextAttemptNumber,
            paymentProvider,
            Total,
            Currency);

        if (attemptResult.IsFailure)
            return Result<PaymentAttempt>.Failure(attemptResult.Error!);

        var attempt = attemptResult.Value;

        _paymentAttempts.Add(attempt);
        PaymentStatus = PaymentStatus.Pending;
        TouchPaymentRevision();

        return Result<PaymentAttempt>.Success(attempt);
    }


    /// <summary>
    /// Can cancel when
    /// OrderStatus = Pending
    /// PaymentStatus = Pending, Failed, Cancelled
    /// </summary>
    public Result EnsureCanCancel()
    {
        if (OrderStatus != OrderStatus.Pending)
            return Result.Failure(OrderErrors.CannotCancel);

        if (PaymentStatus == PaymentStatus.Succeeded)
            return Result.Failure(PaymentErrors.CannotCancelPaidOrder);

        if (PaymentStatus == PaymentStatus.Processing)
            return Result.Failure(PaymentErrors.CannotCancelProcessingPayment);

        return Result.Success();
    }

    private Result UpdatePaymentAttempt(
        Guid paymentAttemptId,
        string paymentProvider,
        string paymentReference,
        Func<PaymentAttempt, Result> updateStatus)
    {
        var attempt = _paymentAttempts.FirstOrDefault(x => x.Id == paymentAttemptId);

        if (attempt is null)
            return Result.Failure(PaymentErrors.PaymentAttemptNotFound);

        var matchingResult = attempt.EnsureMatchesPayment(
            paymentProvider,
            paymentReference);

        if (matchingResult.IsFailure)
            return Result.Failure(matchingResult.Error!);

        var updateResult = updateStatus(attempt);

        if (updateResult.IsFailure)
            return Result.Failure(updateResult.Error!);

        SynchronizePaymentStatus(attempt);
        TouchPaymentRevision();

        return Result.Success();
    }


    private void SynchronizePaymentStatus(PaymentAttempt attempt)
    {
        // A successful payment from any attempt means the order has been paid
        if (attempt.Status == PaymentStatus.Succeeded)
        {
            PaymentStatus = PaymentStatus.Succeeded;
            PaidAtUtc ??= attempt.CompletedAtUtc ?? DateTimeOffset.UtcNow;
            return;
        }

        // Do not let non-successful late events alter a cancelled order.
        if (OrderStatus == OrderStatus.Cancelled)
            return;

        // Never regress an already paid order because of a delayed event
        if (PaymentStatus == PaymentStatus.Succeeded)
            return;

        // Do not let an old attempt overwrite the latest attempt status
        if (CurrentPaymentAttempt?.Id != attempt.Id)
            return;

        PaymentStatus = attempt.Status;
    }
    private Result EnsureItemsCanBeModified()
    {
        if (OrderStatus != OrderStatus.Pending)
            return Result.Failure(OrderErrors.OnlyCanEditPendingOrder);

        if (_paymentAttempts.Count > 0 ||
            PaymentStatus != PaymentStatus.Pending)
        {
            return Result.Failure(OrderErrors.OrderItemsLocked);
        }

        return Result.Success();
    }


    private Result SetIdAndUserId(Guid id, Guid userId)
    {
        if (id == Guid.Empty)
            return Result.Failure(OrderErrors.InvalidId);

        if (userId == Guid.Empty)
            return Result.Failure(OrderErrors.InvalidUserId);

        Id = id;
        UserId = userId;
        return Result.Success();
    }

    private Result SetDeliveryMethod(
        DeliveryMethod deliveryMethod,
        decimal resolvedDeliveryMethodPrice)
    {
        var deliveryMethodResult = OrderDeliveryMethod.FromDeliveryMethod(
            deliveryMethod,
            resolvedDeliveryMethodPrice);

        if (deliveryMethodResult.IsFailure)
            return Result.Failure(deliveryMethodResult.Error!);

        DeliveryMethodId = deliveryMethod.Id;
        DeliveryMethod = deliveryMethodResult.Value;
        ShippingCost = deliveryMethodResult.Value.DeliveryMethodPrice;

        return Result.Success();
    }

    private Result SetShippingAddress(UserAddress address, Guid userId)
    {
        if (address is null)
            return Result.Failure(OrderErrors.ShippingAddressRequired);

        if (address.UserId != userId)
            return Result.Failure(OrderErrors.ShippingAddressNotOwned);


        var shippingAddressResult = ShippingAddress.FromUserAddress(address);
        if (shippingAddressResult.IsFailure)
            return Result.Failure(shippingAddressResult.Error!);

        ShippingAddress = shippingAddressResult.Value;
        return Result.Success();
    }
    private void CalculateTotals()
    {
        SubTotal = _items.Sum(item => item.LineTotal);
        Total = SubTotal + ShippingCost;
    }

    private Result SetCurrency(string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
            return Result.Failure(OrderErrors.InvalidCurrency);

        var normalizedCurrency = currency.Trim().ToLowerInvariant();

        if (normalizedCurrency.Length > MaxCurrencyLength)
            return Result.Failure(OrderErrors.CurrencyLengthExceeded);

        if (normalizedCurrency.Length != MaxCurrencyLength ||
            !normalizedCurrency.All(char.IsAsciiLetter))
        {
            return Result.Failure(OrderErrors.InvalidCurrency);
        }

        Currency = normalizedCurrency;

        return Result.Success();
    }

    private Result SetExchangeRateSnapshot(OrderExchangeRateSnapshot? exchangeRateSnapshot)
    {
        if (exchangeRateSnapshot is null)
        {
            ExchangeRateSnapshot = null;
            return Result.Success();
        }

        if (!string.Equals(
            exchangeRateSnapshot.QuoteCurrency,
            Currency,
            StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure(OrderErrors.ExchangeRateCurrencyMismatch);
        }

        ExchangeRateSnapshot = exchangeRateSnapshot;

        return Result.Success();
    }
    private void TouchPaymentRevision() => PaymentRevision++;

    private Result SetShipmentDetails(string carrier, string trackingNumber)
    {
        if (string.IsNullOrWhiteSpace(carrier))
            return Result.Failure(OrderErrors.CarrierRequired);

        var trimmedCarrier = carrier.Trim();
        if (trimmedCarrier.Length > MaxCarrierLength)
            return Result.Failure(OrderErrors.CarrierLengthExceeded);

        if (string.IsNullOrWhiteSpace(trackingNumber))
            return Result.Failure(OrderErrors.TrackingNumberRequired);

        var trimmedTrackingNumber = trackingNumber.Trim();
        if (trimmedTrackingNumber.Length > MaxTrackingNumberLength)
            return Result.Failure(OrderErrors.TrackingNumberLengthExceeded);

        Carrier = trimmedCarrier;
        TrackingNumber = trimmedTrackingNumber;
        return Result.Success();
    }

}