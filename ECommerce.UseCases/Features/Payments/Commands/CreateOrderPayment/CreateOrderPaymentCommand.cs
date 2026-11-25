using ECommerce.Domain.Common;
using ECommerce.UseCases.Features.Payments.Responses;
using MediatR;

namespace ECommerce.UseCases.Features.Payments.Commands.CreateOrderPayment;

public sealed record CreateOrderPaymentCommand(
    Guid OrderId,
    string PaymentProvider) : IRequest<Result<PaymentSessionResponse>>;
