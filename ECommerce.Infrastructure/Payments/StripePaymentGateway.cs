using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.UseCases.Common.Constants;
using ECommerce.UseCases.Common.Enums;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Common.Options;
using Microsoft.Extensions.Options;
using Stripe;

namespace ECommerce.Infrastructure.Payments;

public sealed class StripePaymentGateway(
    IStripeClient stripeClient,
    IOptions<StripeSettings> stripeOptions)
    : IPaymentGateway
{
    private readonly PaymentIntentService _paymentIntents = new(stripeClient);
    private readonly StripeSettings _settings = stripeOptions.Value;

    public string Provider => PaymentProviderNames.Stripe;

    public async Task<Result<PaymentGatewayPayment>> CreatePaymentAsync(
        PaymentGatewayRequest request,
        CancellationToken cancellationToken = default)
    {

        if (request.AmountInSmallestUnit < 1)
            return Result<PaymentGatewayPayment>.Failure(PaymentErrors.InvalidMinorUnitAmount);

        if (string.IsNullOrWhiteSpace(request.Currency))
            return Result<PaymentGatewayPayment>.Failure(PaymentErrors.InvalidCurrency);

        if (string.IsNullOrWhiteSpace(request.IdempotencyKey))
            return Result<PaymentGatewayPayment>.Failure(PaymentErrors.InvalidIdempotencyKey);

        try
        {
            var paymentIntent = await _paymentIntents.CreateAsync(
                new PaymentIntentCreateOptions
                {
                    Amount = request.AmountInSmallestUnit,
                    Currency = request.Currency.Trim().ToLowerInvariant(),

                    AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
                    {
                        Enabled = true
                    },

                    Metadata = new Dictionary<string, string>
                    {
                        ["order_id"] = request.OrderId.ToString(),
                        ["payment_attempt_id"] = request.PaymentAttemptId.ToString()
                    }
                },
                new RequestOptions
                {
                    IdempotencyKey = request.IdempotencyKey
                },
                cancellationToken);

            return ToPayment(paymentIntent);
        }
        catch (StripeException)
        {
            return Result<PaymentGatewayPayment>.Failure(PaymentErrors.GatewayRequestFailed);
        }
    }

    public async Task<Result<PaymentGatewayPayment>> GetPaymentAsync(
        string paymentReference,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(paymentReference))
            return Result<PaymentGatewayPayment>.Failure(PaymentErrors.InvalidReference);

        try
        {
            var paymentIntent = await _paymentIntents.GetAsync(
                paymentReference,
                cancellationToken: cancellationToken);

            return ToPayment(paymentIntent);
        }
        catch (StripeException)
        {
            return Result<PaymentGatewayPayment>.Failure(PaymentErrors.GatewayRequestFailed);
        }
    }

    public async Task<Result<PaymentGatewayPayment>> CancelPaymentAsync(
        string paymentReference,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(paymentReference))
            return Result<PaymentGatewayPayment>.Failure(PaymentErrors.InvalidReference);

        try
        {
            var paymentIntent = await _paymentIntents.CancelAsync(
                paymentReference,
                cancellationToken: cancellationToken);

            return ToPayment(paymentIntent);
        }
        catch (StripeException)
        {
            return await GetPaymentAsync(
                paymentReference,
                cancellationToken);
        }
    }

    private Result<PaymentGatewayPayment> ToPayment(PaymentIntent paymentIntent)
    {
        if (string.IsNullOrWhiteSpace(paymentIntent.Id))
            return Result<PaymentGatewayPayment>.Failure(PaymentErrors.InvalidReference);

        return Result<PaymentGatewayPayment>.Success(
            new PaymentGatewayPayment(
                PaymentReference: paymentIntent.Id,
                Status: MapStatus(paymentIntent.Status),
                Amount: paymentIntent.Amount,
                AmountReceived: paymentIntent.AmountReceived,
                Currency: paymentIntent.Currency,
                ClientSecret: paymentIntent.ClientSecret,
                RedirectUrl: null,
                PublicKey: _settings.PublishableKey));
    }

    private static PaymentGatewayStatus MapStatus(string? stripeStatus)
    {
        return stripeStatus switch
        {
            "requires_payment_method" =>
                PaymentGatewayStatus.Pending,

            "requires_confirmation" =>
                PaymentGatewayStatus.Pending,

            "requires_action" =>
                PaymentGatewayStatus.RequiresCustomerAction,

            "processing" =>
                PaymentGatewayStatus.Processing,

            "requires_capture" =>
                PaymentGatewayStatus.Processing,

            "succeeded" =>
                PaymentGatewayStatus.Succeeded,

            "canceled" =>
                PaymentGatewayStatus.Cancelled,

            _ => PaymentGatewayStatus.Unknown
        };
    }
}
