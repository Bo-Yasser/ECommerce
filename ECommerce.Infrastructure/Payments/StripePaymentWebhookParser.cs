using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.UseCases.Common.Constants;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Options;
using ECommerce.UseCases.Features.Payments.Models;
using Microsoft.Extensions.Options;
using Stripe;

namespace ECommerce.Infrastructure.Payments;

public sealed class StripePaymentWebhookParser(IOptions<StripeSettings> stripeOptions) : IPaymentWebhookParser
{
    private readonly StripeSettings _settings = stripeOptions.Value;
    public string Provider => PaymentProviderNames.Stripe;

    public Result<PaymentWebhookEvent> ParseAndVerify(PaymentWebhookRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Payload))
            return Result<PaymentWebhookEvent>.Failure(PaymentErrors.InvalidWebhookPayload);

        var signature = request.Headers.FirstOrDefault(
            x => string.Equals(
                x.Key,
                "Stripe-Signature",
                StringComparison.OrdinalIgnoreCase)).Value;

        if (string.IsNullOrWhiteSpace(signature))
            return Result<PaymentWebhookEvent>.Failure(PaymentErrors.InvalidWebhookSignature);

        Event stripeEvent;

        try
        {
            stripeEvent = EventUtility.ConstructEvent(
                request.Payload,
                signature,
                _settings.WebhookSecret);
        }
        catch (StripeException)
        {
            return Result<PaymentWebhookEvent>.Failure(PaymentErrors.InvalidWebhookSignature);
        }
        catch (Exception)
        {
            return Result<PaymentWebhookEvent>.Failure(PaymentErrors.InvalidWebhookPayload);
        }

        var eventType = stripeEvent.Type switch
        {
            "payment_intent.succeeded" =>
                PaymentWebhookEventType.PaymentSucceeded,

            "payment_intent.payment_failed" =>
                PaymentWebhookEventType.PaymentFailed,

            "payment_intent.processing" =>
                PaymentWebhookEventType.PaymentProcessing,

            "payment_intent.canceled" =>
                PaymentWebhookEventType.PaymentCancelled,

            _ => PaymentWebhookEventType.Unsupported
        };

        string? paymentReference = null;
        Guid? paymentAttemptId = null;

        if (eventType != PaymentWebhookEventType.Unsupported)
        {
            var paymentIntent = stripeEvent.Data.Object as PaymentIntent;

            if (paymentIntent is null || string.IsNullOrWhiteSpace(paymentIntent.Id))
                return Result<PaymentWebhookEvent>.Failure(PaymentErrors.InvalidWebhookPayload);

            paymentReference = paymentIntent.Id;

            if (paymentIntent.Metadata is not null &&
                paymentIntent.Metadata.TryGetValue(
                    "payment_attempt_id",
                    out var attemptIdValue) &&
                Guid.TryParse(attemptIdValue, out var parsedAttemptId))
            {
                paymentAttemptId = parsedAttemptId;
            }
        }

        return Result<PaymentWebhookEvent>.Success(
            new PaymentWebhookEvent(
                Provider,
                stripeEvent.Id,
                eventType,
                paymentReference,
                paymentAttemptId));
    }
}