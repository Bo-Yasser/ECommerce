using ECommerce.API.Constants;
using ECommerce.API.Contracts.Requests.Basket;
using ECommerce.API.Contracts.Responses;
using ECommerce.UseCases.Features.Basket.Commands.AddBasketItem;
using ECommerce.UseCases.Features.Basket.Commands.ClearBasket;
using ECommerce.UseCases.Features.Basket.Commands.MergeBasket;
using ECommerce.UseCases.Features.Basket.Commands.RemoveBasketItem;
using ECommerce.UseCases.Features.Basket.Commands.UpdateBasketItemQuantity;
using ECommerce.UseCases.Features.Basket.Queries.GetBasket;
using ECommerce.UseCases.Features.Basket.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

/// <summary>
/// Manages the shopping basket operations. Supports both guest sessions (via cookies/headers) and authenticated user sessions.
/// </summary>
public class BasketController(ISender sender) : ApiControllerBase
{
    private const string GuestSessionCookieName = "guest-session";
    /// <summary>
    /// Retrieves the shopping basket for the current buyer. Creates a new empty basket if one does not exist.
    /// </summary>
    /// <param name="currency">The optional three-letter supported currency code used to display basket prices. If omitted, the store's configured default currency is used.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The current state of the shopping basket including all items and the total price.</returns>
    /// <response code="200">The basket was retrieved or created successfully.</response>
    /// <response code="400">The currency code is invalid or is not supported by the store.</response>
    /// <response code="500">The exchange-rate service could not provide a required currency conversion rate.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<BasketResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<BasketResponse>>> Get(
        [FromQuery] string? currency = null,
        CancellationToken ct = default)
    {
        var result = await sender.Send(
            new GetBasketQuery(currency),
            ct);

        if (result.IsFailure)
            return Problem(result);

        if (result.Value.IsGuest)
            AddOrUpdateGuestCookie(result.Value.BuyerId);

        return Success(result.Value, BasketMessages.RetrievedSuccessfully);
    }

    /// <summary>
    /// Adds a specific quantity of a product to the shopping basket. If the product already exists, the quantity is increased.
    /// </summary>
    /// <param name="request">The payload containing the Product Identifier and the Quantity to add.</param>
    /// <param name="currency">The optional three-letter supported currency code used to display basket prices. If omitted, the store's configured default currency is used.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The updated state of the shopping basket after adding the item.</returns>
    /// <response code="200">The item was successfully added to the basket.</response>
    /// <response code="400">The quantity must be greater than zero, the available stock may be insufficient, the product may be out of stock, or the currency code is invalid or unsupported.</response>
    /// <response code="404">The specified product does not exist in the catalog.</response>
    /// <response code="500">The exchange-rate service could not provide a required currency conversion rate.</response>
    [HttpPost("items")]
    [ProducesResponseType(typeof(ApiResponse<BasketResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<BasketResponse>>> AddItem(
        [FromBody] AddBasketItemRequest request,
        [FromQuery] string? currency = null,
        CancellationToken ct = default)
    {
        var result = await sender.Send(
            new AddBasketItemCommand(
                request.ProductId,
                request.Quantity,
                currency),
            ct);

        if (result.IsFailure)
            return Problem(result);


        if (result.Value.IsGuest)
            AddOrUpdateGuestCookie(result.Value.BuyerId);


        return Success(result.Value, BasketMessages.ItemAddedSuccessfully);
    }

    /// <summary>
    /// Updates the exact quantity of an existing item in the shopping basket.
    /// </summary>
    /// <param name="productId">The unique identifier of the product currently in the basket.</param>
    /// <param name="request">The payload containing the new exact quantity.</param>
    /// <param name="currency">The optional three-letter supported currency code used to display basket prices. If omitted, the store's configured default currency is used.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The updated state of the shopping basket after adjusting the quantity.</returns>
    /// <response code="200">The item quantity was successfully updated.</response>
    /// <response code="400">The quantity must be greater than zero, must not exceed the available stock, or the currency code is invalid or unsupported.</response>
    /// <response code="404">The product, basket, or specified basket item was not found.</response>
    /// <response code="500">The exchange-rate service could not provide a required currency conversion rate.</response>
    [HttpPut("items/{productId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<BasketResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<BasketResponse>>> UpdateItemQuantity(
        Guid productId,
        [FromBody] UpdateBasketItemQuantityRequest request,
        [FromQuery] string? currency = null,
        CancellationToken ct = default)
    {
        var result = await sender.Send(
            new UpdateBasketItemQuantityCommand(
                productId,
                request.Quantity,
                currency),
            ct);

        if (result.IsFailure)
            return Problem(result);

        if (result.Value.IsGuest)
            AddOrUpdateGuestCookie(result.Value.BuyerId);

        return Success(result.Value, BasketMessages.ItemQuantityUpdatedSuccessfully);
    }

    /// <summary>
    /// Removes a specific product completely from the shopping basket, regardless of its current quantity.
    /// </summary>
    /// <param name="productId">The unique identifier of the product to remove.</param>
    /// <param name="currency">The optional three-letter supported currency code used to display basket prices. If omitted, the store's configured default currency is used.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The updated state of the shopping basket after removing the item.</returns>
    /// <response code="200">The item was successfully removed from the basket.</response>
    /// <response code="400">The current buyer session is missing or invalid, or the currency code is invalid or unsupported.</response>
    /// <response code="404">The specified product was not found in the current basket.</response>
    /// <response code="500">The exchange-rate service could not provide a required currency conversion rate.</response>
    [HttpDelete("items/{productId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<BasketResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<BasketResponse>>> RemoveItem(
        Guid productId,
        [FromQuery] string? currency = null,
        CancellationToken ct = default)
    {

        var result = await sender.Send(
            new RemoveBasketItemCommand(productId, currency),
            ct);

        if (result.IsFailure)
            return Problem(result);

        if (result.Value.IsGuest)
            AddOrUpdateGuestCookie(result.Value.BuyerId);

        return Success(result.Value, BasketMessages.ItemRemovedSuccessfully);
    }

    /// <summary>
    /// Empties the shopping basket by removing all items, resetting the total price to zero.
    /// </summary>
    /// <param name="currency">The optional three-letter supported currency code used to display basket prices. If omitted, the store's configured default currency is used.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The updated, empty state of the shopping basket.</returns>
    /// <response code="200">The basket was successfully cleared.</response>
    /// <response code="400">The currency code is invalid or is not supported by the store.</response>
    [HttpDelete]
    [ProducesResponseType(typeof(ApiResponse<BasketResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<BasketResponse>>> Clear(
        [FromQuery] string? currency = null,
        CancellationToken ct = default)
    {

        var result = await sender.Send(
            new ClearBasketCommand(currency),
            ct);

        if (result.IsFailure)
            return Problem(result);

        if (result.Value.IsGuest)
            AddOrUpdateGuestCookie(result.Value.BuyerId);

        return Success(result.Value, BasketMessages.ClearedSuccessfully);
    }

    /// <summary>
    /// Merges the contents of a guest (anonymous) basket into the current authenticated user's basket.
    /// </summary>
    /// <param name="currency">The optional three-letter supported currency code used to display basket prices. If omitted, the store's configured default currency is used.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The updated authenticated user's basket together with any quantity or availability adjustments applied during the merge.</returns>
    /// <response code="200">The anonymous basket was merged successfully, including any adjustments applied to match the available stock or quantity limits.</response>
    /// <response code="400">The current buyer or guest session is invalid, or the currency code is invalid or unsupported.</response>
    /// <response code="401">Unauthorized user</response>
    /// <response code="404">The anonymous basket was not found or contains no items.</response>
    /// <response code="500">The exchange-rate service could not provide a required currency conversion rate.</response>
    [HttpPost("merge")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<MergeBasketResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<MergeBasketResponse>>> Merge(
        [FromQuery] string? currency = null,
        CancellationToken ct = default)
    {

        var result = await sender.Send(
            new MergeBasketCommand(currency),
            ct);

        if (result.IsFailure)
            return Problem(result);

        Response.Cookies.Delete(GuestSessionCookieName);

        return Success(result.Value, BasketMessages.MergedSuccessfully);
    }

    private void AddOrUpdateGuestCookie(Guid buyerId)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(30)
        };

        Response.Cookies.Append(GuestSessionCookieName, buyerId.ToString(), cookieOptions);
    }

}