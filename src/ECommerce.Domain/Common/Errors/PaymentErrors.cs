namespace ECommerce.Domain.Common.Errors;

using ECommerce.Domain.Entities.OrderAggregate;

public static class PaymentErrors
{
    // Order payment rules

    public static readonly Error InvalidOrderId =
        Error.Validation(
            "Payment.Order.InvalidId",
            "Order id is invalid.");

    public static readonly Error CannotPayCancelledOrder =
        Error.Conflict(
            "Payment.Order.CannotPayCancelled",
            "Cancelled orders cannot be paid.");

    public static readonly Error OrderNotPayable =
        Error.Conflict(
            "Payment.Order.NotPayable",
            "The order is not in a state that allows payment.");

    public static readonly Error OrderAlreadyPaid =
        Error.Conflict(
            "Payment.Order.AlreadyPaid",
            "The order has already been paid.");

    public static readonly Error OrderPaymentProcessing =
        Error.Conflict(
            "Payment.Order.PaymentProcessing",
            "A payment is already being processed for this order.");

    public static readonly Error PaymentRequiredToProcessOrder =
        Error.Conflict(
            "Payment.Order.PaymentRequiredToProcessOrder",
            "The order cannot be processed before payment succeeds.");

    public static readonly Error CannotCancelPaidOrder =
        Error.Conflict(
            "Payment.Order.CannotCancelPaidOrder",
            "A paid order cannot be cancelled through the normal cancellation flow.");

    public static readonly Error CannotCancelProcessingPayment =
        Error.Conflict(
            "Payment.Order.CannotCancelProcessingPayment",
            "The order cannot be cancelled while payment is being processed.");

    public static readonly Error ActiveAttemptExists =
        Error.Conflict(
            "Payment.Order.ActiveAttemptExists",
            "A previous payment attempt must be completed or cancelled before starting another attempt.");

    public static readonly Error ActiveAttemptMustBeCancelled =
        Error.Conflict(
            "Payment.Order.ActiveAttemptMustBeCancelled",
            "Active payment attempts must be cancelled before cancelling the order.");

    // PaymentAttempt

    public static readonly Error PaymentAttemptNotFound =
        Error.NotFound(
            "Payment.Attempt.NotFound",
            "Payment attempt was not found.");

    public static readonly Error InvalidAttemptNumber =
        Error.Validation(
            "Payment.Attempt.InvalidNumber",
            "Payment attempt number must be greater than zero.");

    public static readonly Error InvalidAttemptState =
        Error.Conflict(
            "Payment.Attempt.InvalidState",
            "The payment attempt cannot transition to the requested state.");

    public static readonly Error InvalidAmount =
        Error.Validation(
            "Payment.Attempt.InvalidAmount",
            "Payment attempt amount must be greater than zero.");

    public static readonly Error InvalidCurrency =
        Error.Validation(
            "Payment.Attempt.InvalidCurrency",
            "Payment attempt currency is invalid.");

    public static readonly Error InvalidProvider =
        Error.Validation(
            "Payment.Attempt.InvalidProvider",
            "Payment provider is invalid.");

    public static readonly Error ProviderLengthExceeded =
        Error.Validation(
            "Payment.Attempt.ProviderLengthExceeded",
            $"Payment provider cannot exceed {PaymentAttempt.MaxPaymentProviderLength} characters.");

    public static readonly Error ProviderMismatch =
        Error.Conflict(
            "Payment.Attempt.ProviderMismatch",
            "Payment provider does not match the provider associated with this attempt.");

    public static readonly Error InvalidReference =
        Error.Validation(
            "Payment.Attempt.InvalidReference",
            "Payment reference is invalid.");

    public static readonly Error ReferenceLengthExceeded =
        Error.Validation(
            "Payment.Attempt.ReferenceLengthExceeded",
            $"Payment reference cannot exceed {PaymentAttempt.MaxPaymentReferenceLength} characters.");

    public static readonly Error ReferenceMismatch =
        Error.Conflict(
            "Payment.Attempt.ReferenceMismatch",
            "Payment reference does not match the reference associated with this attempt.");

    public static readonly Error CannotCancelSucceededAttempt =
        Error.Conflict(
            "Payment.Attempt.CannotCancelSucceeded",
            "A succeeded payment attempt cannot be cancelled.");

    public static readonly Error PaymentAttemptReferenceMissing =
        Error.Conflict(
            "Payment.Attempt.ReferenceMissing",
            "The payment attempt has no provider reference and must be recovered before this operation can continue.");


    // ProcessedPaymentEvent Errors
    public static readonly Error InvalidProcessedPaymentEventId =
        Error.Validation(
            "Payment.Events.InvalidProcessedPaymentEventId",
            "Processed payment event id is invalid.");

    public static readonly Error InvalidPaymentEventId =
        Error.Validation(
            "Payment.Events.InvalidPaymentEventId",
            "Payment event id is invalid.");

    public static readonly Error InvalidProcessedPaymentEventType =
        Error.Validation(
            "Payment.Events.InvalidProcessedPaymentEventType",
            "Processed payment event type is invalid.");

    // Application Errors

    public static readonly Error UnAuthorizedUser =
        Error.UnAuthorized(
            "Payment.Auth.UnAuthorized",
            "Unauthorized user please sign in.");

    public static readonly Error InvalidWebhookSignature =
        Error.Validation(
            "Payment.Webhook.InvalidSignature",
            "The payment webhook signature is invalid.");

    public static readonly Error InvalidWebhookPayload =
        Error.Validation(
            "Payment.Webhook.InvalidPayload",
            "The webhook payload is invalid.");

    public static readonly Error UnsupportedPaymentProvider =
        Error.Validation(
            "Payment.Gateway.UnsupportedProvider",
            "The selected payment provider is not supported.");

    public static readonly Error GatewayRequestFailed =
        Error.Failure(
            "Payment.Gateway.RequestFailed",
            "The payment provider could not process the request.");

    public static readonly Error InvalidIdempotencyKey =
        Error.Validation(
            "Payment.Gateway.InvalidIdempotencyKey",
            "The idempotency key is invalid.");

    public static readonly Error PaymentAmountMismatch =
        Error.Conflict(
            "Payment.Gateway.AmountMismatch",
            "The amount returned by the payment provider does not match the payment attempt amount.");

    public static readonly Error PaymentCurrencyMismatch =
        Error.Conflict(
            "Payment.Gateway.CurrencyMismatch",
            "The currency returned by the payment provider does not match the payment attempt currency.");

    public static readonly Error UnknownGatewayStatus =
        Error.Failure(
            "Payment.Gateway.UnknownStatus",
            "The payment provider returned an unsupported payment status.");

    public static readonly Error CancellationNotConfirmed =
        Error.Conflict(
            "Payment.Gateway.CancellationNotConfirmed",
            "The payment provider did not confirm cancellation of the existing payment.");

    public static readonly Error InvalidMinorUnitAmount =
        Error.Validation(
            "Payment.Gateway.InvalidMinorUnitAmount",
            "Payment amount in the currency's minor unit must be greater than zero.");
}