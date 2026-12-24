using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Entities.OrderAggregate;

public sealed class PaymentAttempt : BaseEntity
{
    public const int MaxPaymentProviderLength = 50;
    public const int MaxPaymentReferenceLength = 255;
    public const int MaxCurrencyLength = 3;

    public Guid OrderId { get; private set; }

    public int AttemptNumber { get; private set; }

    public string PaymentProvider { get; private set; } = null!;

    public string? PaymentReference { get; private set; }

    public decimal Amount { get; private set; }

    public string Currency { get; private set; } = null!;

    public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;

    public DateTimeOffset? CompletedAtUtc { get; private set; }

    internal bool IsActive =>
        Status is PaymentStatus.Pending or PaymentStatus.Processing;

    internal bool IsTerminal =>
        Status is PaymentStatus.Succeeded
            or PaymentStatus.Failed
            or PaymentStatus.Cancelled;

    private PaymentAttempt()
    {
    }

    private PaymentAttempt(
        Guid orderId,
        int attemptNumber,
        string paymentProvider,
        decimal amount,
        string currency)
    {
        Id = Guid.NewGuid();
        OrderId = orderId;
        AttemptNumber = attemptNumber;
        PaymentProvider = paymentProvider;
        Amount = amount;
        Currency = currency;
    }

    internal static Result<PaymentAttempt> Create(
        Guid orderId,
        int attemptNumber,
        string paymentProvider,
        decimal amount,
        string currency)
    {
        if (orderId == Guid.Empty)
            return Result<PaymentAttempt>.Failure(PaymentErrors.InvalidOrderId);

        if (attemptNumber <= 0)
            return Result<PaymentAttempt>.Failure(PaymentErrors.InvalidAttemptNumber);

        var providerResult = NormalizeProvider(paymentProvider);

        if (providerResult.IsFailure)
            return Result<PaymentAttempt>.Failure(providerResult.Error!);

        if (amount <= 0)
            return Result<PaymentAttempt>.Failure(PaymentErrors.InvalidAmount);

        var currencyResult = NormalizeCurrency(currency);

        if (currencyResult.IsFailure)
            return Result<PaymentAttempt>.Failure(currencyResult.Error!);

        return Result<PaymentAttempt>.Success(
            new PaymentAttempt(
                orderId,
                attemptNumber,
                providerResult.Value,
                amount,
                currencyResult.Value));
    }

    internal Result ApplyPaymentUpdate(
        string paymentProvider,
        string paymentReference,
        PaymentStatus? targetStatus)
    {
        var referenceResult = ValidatePaymentReference(paymentReference);

        if (referenceResult.IsFailure)
            return Result.Failure(referenceResult.Error!);

        if (targetStatus is null)
            return Result.Failure(PaymentErrors.UnknownGatewayStatus);

        var providerResult = ValidatePaymentProvider(paymentProvider);

        if (providerResult.IsFailure)
            return providerResult;

        var transitionResult = ValidateStatusTransition(targetStatus.Value);

        if (transitionResult.IsFailure)
            return transitionResult;

        if (PaymentReference is null)
            PaymentReference = referenceResult.Value;

        if (!(IsTerminal && Status == targetStatus.Value))
            SetStatus(targetStatus.Value);

        return Result.Success();
    }
    private Result ValidateStatusTransition(PaymentStatus targetStatus)
    {
        // (Succeeded, Canclled, Failed) CANNOT BE (Pending, Processing)
        if (targetStatus is PaymentStatus.Pending or PaymentStatus.Processing)
        {
            if (IsTerminal)
                return Result.Failure(PaymentErrors.InvalidAttemptState);

            return Result.Success();
        }

        if (targetStatus == PaymentStatus.Succeeded)
            return Result.Success();

        if (targetStatus == PaymentStatus.Failed)
        {
            if (Status is PaymentStatus.Succeeded or PaymentStatus.Cancelled)
                return Result.Failure(PaymentErrors.InvalidAttemptState);

            return Result.Success();
        }

        if (targetStatus == PaymentStatus.Cancelled)
        {
            if (Status == PaymentStatus.Cancelled)
                return Result.Success();

            if (IsTerminal)
                return Result.Failure(PaymentErrors.InvalidAttemptState);

            return Result.Success();
        }

        return Result.Failure(PaymentErrors.InvalidAttemptState);
    }

    private Result<string> ValidatePaymentReference(string paymentReference)
    {
        var referenceResult = NormalizeReference(paymentReference);

        if (referenceResult.IsFailure)
            return Result<string>.Failure(referenceResult.Error!);

        var normalizedReference = referenceResult.Value;

        if (PaymentReference is not null)
        {
            if (!string.Equals(
                PaymentReference,
                normalizedReference,
                StringComparison.Ordinal))
            {
                return Result<string>.Failure(PaymentErrors.ReferenceMismatch);
            }

            return Result<string>.Success(normalizedReference);
        }

        if (Status is PaymentStatus.Succeeded or PaymentStatus.Cancelled)
            return Result<string>.Failure(PaymentErrors.InvalidAttemptState);

        return Result<string>.Success(normalizedReference);
    }
    private Result ValidatePaymentProvider(string paymentProvider)
    {
        var providerResult = NormalizeProvider(paymentProvider);

        if (providerResult.IsFailure)
            return Result.Failure(providerResult.Error!);

        if (!string.Equals(
            PaymentProvider,
            providerResult.Value,
            StringComparison.Ordinal))
        {
            return Result.Failure(PaymentErrors.ProviderMismatch);
        }

        return Result.Success();
    }

    private void SetStatus(PaymentStatus status)
    {
        Status = status;

        CompletedAtUtc = status is
            PaymentStatus.Succeeded or
            PaymentStatus.Failed or
            PaymentStatus.Cancelled
                ? DateTimeOffset.UtcNow
                : null;
    }

    private static Result<string> NormalizeProvider(string paymentProvider)
    {
        if (string.IsNullOrWhiteSpace(paymentProvider))
            return Result<string>.Failure(PaymentErrors.InvalidProvider);

        var normalized = paymentProvider.Trim().ToLowerInvariant();

        if (normalized.Length > MaxPaymentProviderLength)
            return Result<string>.Failure(PaymentErrors.ProviderLengthExceeded);

        if (!normalized.All(c => char.IsAsciiLetterOrDigit(c) || c == '-'))
            return Result<string>.Failure(PaymentErrors.InvalidProvider);

        return Result<string>.Success(normalized);
    }

    private static Result<string> NormalizeReference(string paymentReference)
    {
        if (string.IsNullOrWhiteSpace(paymentReference))
            return Result<string>.Failure(PaymentErrors.InvalidReference);

        var normalized = paymentReference.Trim();

        if (normalized.Length > MaxPaymentReferenceLength)
            return Result<string>.Failure(PaymentErrors.ReferenceLengthExceeded);

        return Result<string>.Success(normalized);
    }

    private static Result<string> NormalizeCurrency(string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
            return Result<string>.Failure(PaymentErrors.InvalidCurrency);

        var normalized = currency.Trim().ToLowerInvariant();

        if (normalized.Length != MaxCurrencyLength ||
            !normalized.All(char.IsAsciiLetter))
        {
            return Result<string>.Failure(PaymentErrors.InvalidCurrency);
        }

        return Result<string>.Success(normalized);
    }
}
