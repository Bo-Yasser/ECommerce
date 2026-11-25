using ECommerce.UseCases.Features.Payments.Commands.HandlePaymentWebhook;
using ECommerce.UseCases.Features.Payments.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

public class PaymentsController(ISender sender) : ApiControllerBase
{
    /// <summary>
    /// Receives Stripe webhook notifications and processes supported payment events.
    /// Validates the webhook signature before handling the event.
    /// </summary>
    /// <param name="ct">
    /// A cancellation token to observe while reading the request and processing the event.
    /// </param>
    /// <returns>
    /// Returns an empty successful HTTP response when the event is handled
    /// or intentionally ignored because its type is unsupported.
    /// </returns>
    /// <response code="200">The webhook event was processed successfully or no action was required.</response>
    /// <response code="400">The webhook signature or payload is invalid, or required payment data is missing.</response>
    /// <response code="500">An unexpected error occurred while processing the webhook event.</response>
    [HttpPost("webhook/{provider}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Webhook(
        string provider,
        CancellationToken ct = default)
    {
        using var reader = new StreamReader(Request.Body);

        var payload = await reader.ReadToEndAsync(ct);

        var headers = Request.Headers.ToDictionary(
            x => x.Key,
            x => x.Value.ToString(),
            StringComparer.OrdinalIgnoreCase);

        var result = await sender.Send(
            new HandlePaymentWebhookCommand(
                provider,
                new PaymentWebhookRequest(payload, headers)),
            ct);

        if (result.IsFailure)
            return Problem(result);

        return Ok();
    }


}

