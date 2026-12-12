using ECommerce.UseCases.Features.Payments.Commands.HandlePaymentWebhook;
using ECommerce.UseCases.Features.Payments.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

public class PaymentsController(ISender sender) : ApiControllerBase
{

    /// <summary>Receives Stripe webhook notifications and processes supported payment events.</summary>
    /// <param name="provider">The payment provider identifier specified in the route. The currently configured webhook parser supports Stripe.</param>
    /// <param name="ct">A cancellation token to observe while reading the request and processing the event.</param>
    /// <returns>An empty successful HTTP response when the event is processed, has already been processed, or is intentionally ignored because its event type is unsupported.</returns>
    /// <response code="200">The webhook event was processed successfully, had already been processed, or was ignored because its type is unsupported.</response>
    /// <response code="400">The provider is unsupported, the webhook signature or payload is invalid, or required payment data is missing.</response>
    /// <response code="404">The order or payment attempt associated with the webhook event could not be found.</response>
    /// <response code="409">The payment details received from the provider conflict with the stored payment attempt or order state.</response>
    /// <response code="500">The payment provider could not complete the required request, or an unexpected error occurred while processing the webhook.</response>
    [HttpPost("webhook/{provider}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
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

