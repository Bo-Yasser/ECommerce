using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;

namespace ECommerce.Domain.Entities.PaymentAggregate;

public sealed class ProcessedPaymentEvent : BaseEntity
{
    public const int MaxPaymentProviderLength = 50;
    public const int MaxEventIdLength = 255;
    public const int MaxEventTypeLength = 100;
    public const int MaxPaymentReferenceLength = 255;

    public string Provider { get; private set; } = null!;

    public string EventId { get; private set; } = null!;

    public string EventType { get; private set; } = null!;

    public string? PaymentReference { get; private set; }

    private ProcessedPaymentEvent()
    {
    }

    private ProcessedPaymentEvent(
        Guid id,
        string provider,
        string eventId,
        string eventType,
        string? paymentReference)
    {
        Id = id;
        Provider = provider;
        EventId = eventId;
        EventType = eventType;
        PaymentReference = paymentReference;
    }

    public static Result<ProcessedPaymentEvent> Create(
        Guid id,
        string provider,
        string eventId,
        string eventType,
        string? paymentReference)
    {
        if (id == Guid.Empty)
            return Result<ProcessedPaymentEvent>.Failure(PaymentErrors.InvalidProcessedPaymentEventId);

        if(string.IsNullOrWhiteSpace(eventId))
            return Result<ProcessedPaymentEvent>.Failure(PaymentErrors.InvalidPaymentEventId);

        var normalizedEventId = eventId.Trim();
        if (normalizedEventId.Length > MaxEventIdLength)
            return Result<ProcessedPaymentEvent>.Failure(PaymentErrors.InvalidPaymentEventId);

        if (string.IsNullOrWhiteSpace(eventType))
            return Result<ProcessedPaymentEvent>.Failure(PaymentErrors.InvalidProcessedPaymentEventType);

        var normalizedEventType = eventType.Trim();
        if (normalizedEventType.Length > MaxEventTypeLength)
            return Result<ProcessedPaymentEvent>.Failure(PaymentErrors.InvalidProcessedPaymentEventType);

        var providerResult = NormalizeProvider(provider);
        if (providerResult.IsFailure)
            return Result<ProcessedPaymentEvent>.Failure(providerResult.Error!);

        Result<string>? referenceResult;

        if (paymentReference is null)
        {
            referenceResult = null;
        }
        else
        {
            referenceResult = NormalizeReference(paymentReference);
            if (referenceResult.IsFailure)
                return Result<ProcessedPaymentEvent>.Failure(referenceResult.Error!);
        }

        return Result<ProcessedPaymentEvent>.Success(
            new ProcessedPaymentEvent(
                id,
                providerResult.Value,
                normalizedEventId,
                normalizedEventType,
                referenceResult?.Value));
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


}