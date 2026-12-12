using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.OrderAggregate;
using ECommerce.UseCases.Common.Enums;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Common.Utilities;

namespace ECommerce.UseCases.Common.Validations;

public static class PaymentGatewayPaymentValidation
{
    public static Result Validate(
        PaymentAttempt attempt,
        PaymentGatewayPayment payment)
    {
        if (string.IsNullOrWhiteSpace(payment.PaymentReference))
            return Result.Failure(PaymentErrors.InvalidReference);

        var expectedAmountResult = CurrencyMinorUnitConverter.ToMinorUnits(
            attempt.Amount,
            attempt.Currency);

        if (expectedAmountResult.IsFailure)
            return Result.Failure(PaymentErrors.InvalidMinorUnitAmount);

        var expectedAmount = expectedAmountResult.Value;

        if (payment.Amount is null || payment.Amount.Value != expectedAmount)
            return Result.Failure(PaymentErrors.PaymentAmountMismatch);

        if (!string.Equals(
                payment.Currency,
                attempt.Currency,
                StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure(PaymentErrors.PaymentCurrencyMismatch);
        }

        if (payment.Status == PaymentGatewayStatus.Succeeded &&
            (payment.AmountReceived is null ||
             payment.AmountReceived.Value != expectedAmount))
        {
            return Result.Failure(PaymentErrors.PaymentAmountMismatch);
        }

        return Result.Success();
    }
}