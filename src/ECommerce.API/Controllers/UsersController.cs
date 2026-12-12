using Azure;
using ECommerce.API.Constants;
using ECommerce.API.Contracts.Responses;
using ECommerce.UseCases.Features.Users.Commands.AddUserAddress;
using ECommerce.UseCases.Features.Users.Commands.ChangePassword;
using ECommerce.UseCases.Features.Users.Commands.DeleteUserAddress;
using ECommerce.UseCases.Features.Users.Commands.SetDefaultUserAddress;
using ECommerce.UseCases.Features.Users.Commands.UpdateProfile;
using ECommerce.UseCases.Features.Users.Commands.UpdateUserAddress;
using ECommerce.UseCases.Features.Users.Queries.GetCurrentUser;
using ECommerce.UseCases.Features.Users.Queries.GetUserAddress;
using ECommerce.UseCases.Features.Users.Queries.GetUserAddresses;
using ECommerce.UseCases.Features.Users.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;


/// <summary>
/// Manages the authenticated user's profile, shipping addresses, and password.
/// </summary>
[Authorize]
public class UsersController(ISender sender) : ApiControllerBase
{
    private const string AccessTokenCookie = "X-Access-Token";
    private string ApiVersionPath => $"/api/v{(HttpContext.GetRouteValue("version")?.ToString() ?? "1.0")}";

    /// <summary>
    /// Retrieves the profile details of the currently authenticated user.
    /// </summary>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>An API response containing the user's profile information.</returns>
    /// <response code="200">The user profile was retrieved successfully.</response>
    /// <response code="401">The user is not authenticated or the access token is missing/invalid.</response>
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<UserProfileResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<UserProfileResponse>>> GetCurrentUser(CancellationToken ct = default)
    {
        var result = await sender.Send(new GetCurrentUserQuery(), ct);
        if(result.IsFailure)
            return Problem(result);

        return Success(result.Value, UserMessages.ProfileRetrievedSuccessfully);
    }

    /// <summary>
    /// Updates the profile details of the currently authenticated user.
    /// </summary>
    /// <param name="request">The payload containing the profile fields to update.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the operation to complete.</param>
    /// <returns>An API response containing the updated user profile.</returns>
    /// <response code="200">The user profile was updated successfully.</response>
    /// <response code="400">The request payload is invalid or the update failed validation.</response>
    /// <response code="401">The request does not contain a valid access token.</response>
    /// <response code="404">The authenticated user account could not be found.</response>
    [HttpPut("me")]
    [ProducesResponseType(typeof(ApiResponse<UserProfileResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserProfileResponse>>> UpdateProfile(
        [FromBody] UpdateProfileCommand request,
        CancellationToken ct = default)
    {
        var result = await sender.Send(request, ct);

        if (result.IsFailure)
            return Problem(result);

        return Success(result.Value, UserMessages.ProfileUpdatedSuccessfully);
    }



    /// <summary>
    /// Retrieves all saved shipping addresses for the currently authenticated user.
    /// </summary>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>An API response containing a list of the user's addresses.</returns>
    /// <response code="200">The user's addresses were retrieved successfully (returns an empty list if none exist).</response>
    /// <response code="401">The user is not authenticated or the access token is missing/invalid.</response>
    [HttpGet("me/addresses")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<UserAddressResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<UserAddressResponse>>>> GetUserAddresses(CancellationToken ct = default)
    {
        var result = await sender.Send(new GetUserAddressesQuery(), ct);
        if (result.IsFailure)
            return Problem(result);

        return Success(result.Value, UserMessages.AddressesRetrievedSuccessfully);
    }


    /// <summary>
    /// Retrieves a specific shipping address belonging to the currently authenticated user.
    /// </summary>
    /// <param name="id">The unique identifier of the shipping address.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the operation to complete.</param>
    /// <returns>An API response containing the requested shipping address.</returns>
    /// <response code="200">The address was retrieved successfully.</response>
    /// <response code="400">The address identifier or request is invalid.</response>
    /// <response code="401">The request does not contain a valid access token.</response>
    /// <response code="404">The address was not found or does not belong to the authenticated user.</response>
    [HttpGet("me/addresses/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<UserAddressResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserAddressResponse>>> GetUserAddress(
        [FromRoute] Guid id,
        CancellationToken ct = default)
    {
        var result = await sender.Send(new GetUserAddressQuery(id), ct);
        if (result.IsFailure)
            return Problem(result);

        return Success(result.Value, UserMessages.AddressRetrievedSuccessfully);
    }


    /// <summary>
    /// Adds a new shipping address to the currently authenticated user's profile.
    /// </summary>
    /// <param name="request">The payload containing the shipping address details.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the operation to complete.</param>
    /// <returns>A created response containing the new address and its location.</returns>
    /// <response code="201">The address was created successfully.</response>
    /// <response code="400">The request payload is invalid or fails validation.</response>
    /// <response code="401">The request does not contain a valid access token.</response>
    [HttpPost("me/addresses")]
    [ProducesResponseType(typeof(ApiResponse<UserAddressResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<UserAddressResponse>>> AddUserAddress(
        [FromBody] AddUserAddressCommand request,
        CancellationToken ct = default)
    {
        var result = await sender.Send(request, ct);

        if (result.IsFailure)
            return Problem(result);

        var response = ApiResponse<UserAddressResponse>.Ok(
            result.Value,
            HttpContext.TraceIdentifier,
            UserMessages.AddressAddedSuccessfully);

        return CreatedAtAction(
            actionName: nameof(GetUserAddress),
            routeValues: new { id = result.Value.Id },
            value: response);
    }


    /// <summary>
    /// Updates a shipping address belonging to the currently authenticated user.
    /// </summary>
    /// <param name="request">The payload containing the address identifier and updated address details.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the operation to complete.</param>
    /// <returns>An API response containing the updated shipping address.</returns>
    /// <response code="200">The address was updated successfully.</response>
    /// <response code="400">The request payload is invalid or fails validation.</response>
    /// <response code="401">The request does not contain a valid access token.</response>
    /// <response code="404">The address was not found or does not belong to the authenticated user.</response>
    [HttpPut("me/addresses")]
    [ProducesResponseType(typeof(ApiResponse<UserAddressResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserAddressResponse>>> UpdateUserAddress(
        [FromBody] UpdateUserAddressCommand request,
        CancellationToken ct = default)
    {
        var result = await sender.Send(request, ct);

        if (result.IsFailure)
            return Problem(result);

        return Success(result.Value, UserMessages.AddressUpdatedSuccessfully);
    }


    /// <summary>
    /// Deletes a shipping address belonging to the currently authenticated user.
    /// </summary>
    /// <param name="request">The payload identifying the shipping address to delete.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the operation to complete.</param>
    /// <returns>An API response indicating whether the address was deleted successfully.</returns>
    /// <response code="200">The address was deleted successfully.</response>
    /// <response code="400">The request is invalid or the address cannot be deleted.</response>
    /// <response code="401">The request does not contain a valid access token.</response>
    /// <response code="404">The address was not found or does not belong to the authenticated user.</response>
    [HttpDelete("me/addresses")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteUserAddress(
        [FromBody] DeleteUserAddressCommand request,
        CancellationToken ct = default)
    {
        var result = await sender.Send(request, ct);

        if (result.IsFailure)
            return Problem(result);

        return Success(UserMessages.AddressRemovedSuccessfully);
    }


    /// <summary>
    /// Sets a shipping address as the default address for the currently authenticated user.
    /// </summary>
    /// <param name="request">The payload identifying the address to set as the default.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the operation to complete.</param>
    /// <returns>An API response indicating whether the default address was updated successfully.</returns>
    /// <response code="200">The default address was updated successfully.</response>
    /// <response code="400">The request is invalid or the address cannot be set as the default.</response>
    /// <response code="401">The request does not contain a valid access token.</response>
    /// <response code="404">The address was not found or does not belong to the authenticated user.</response>
    [HttpPost("me/addresses/default-address")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetDefaultUserAddress(
        [FromBody] SetDefaultUserAddressCommand request,
        CancellationToken ct = default)
    {
        var result = await sender.Send(request, ct);

        if (result.IsFailure)
            return Problem(result);

        return Success(UserMessages.DefaultAddressSetSuccessfully);
    }


    /// <summary>
    /// Changes the authenticated user's password after validating the current password. Existing access tokens become invalid. Optionally revokes all other active sessions while preserving the current session's refresh token.
    /// </summary>
    /// <param name="request">The payload containing the current password, new password, and whether other active sessions should be revoked.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the operation to complete.</param>
    /// <returns>An API response indicating that the password was changed successfully.</returns>
    /// <response code="200">The password was changed successfully. Previously issued access tokens become invalid. When requested, refresh tokens belonging to other sessions are revoked, while the current session's refresh token remains usable.</response>
    /// <response code="400">The current password is incorrect, the new password is invalid, or the new password does not satisfy the password policy.</response>
    /// <response code="401">The request does not contain a valid access token.</response>
    /// <response code="404">The authenticated user account could not be found.</response>
    [HttpPost("me/password")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordCommand request,
        CancellationToken ct = default)
    {
        var result = await sender.Send(request, ct);

        if (result.IsFailure)
            return Problem(result);

        DeleteAccessTokenCookie();

        return Success(UserMessages.PasswordChangedSuccessfully);
    }

    private void DeleteAccessTokenCookie()
    {
        Response.Cookies.Delete(AccessTokenCookie, new CookieOptions { Path = ApiVersionPath });
    }
}
