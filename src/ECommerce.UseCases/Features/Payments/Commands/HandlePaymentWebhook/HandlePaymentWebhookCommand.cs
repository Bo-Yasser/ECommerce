using ECommerce.Domain.Common;
using ECommerce.UseCases.Features.Payments.Models;
using MediatR;

namespace ECommerce.UseCases.Features.Payments.Commands.HandlePaymentWebhook;

public sealed record HandlePaymentWebhookCommand(
    string Provider,
    PaymentWebhookRequest Request) : IRequest<Result>;