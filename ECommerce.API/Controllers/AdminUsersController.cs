using ECommerce.API.Constants;
using ECommerce.API.Contracts.Responses;
using ECommerce.Domain.Constants;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Features.AdminUsers.Commands.GrantAdminRole;
using ECommerce.UseCases.Features.AdminUsers.Commands.RevokeAdminRole;
using ECommerce.UseCases.Features.AdminUsers.Commands.SetUserLock;
using ECommerce.UseCases.Features.AdminUsers.Queries.GetPagedUsers;
using ECommerce.UseCases.Features.AdminUsers.Queries.GetUserDetails;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

/// <summary>
/// Provides administrative endpoints for retrieving and managing user accounts.
/// </summary>
[Route("api/v{version:apiVersion}/admin/users")]
[Authorize(Roles = $"{Roles.Admin},{Roles.SuperAdmin}")]
public class AdminUsersController(ISender sender) : ApiControllerBase
{
    /// <summary>
    /// Retrieves a paginated list of users using the specified search, filtering, and sorting criteria.
    /// </summary>
    /// <param name="request">The pagination, search, filtering, and sorting options.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the operation to complete.</param>
    /// <returns>An API response containing the requested page of users.</returns>
    /// <response code="200">The users were retrieved successfully.</response>
    /// <response code="400">The request contains invalid pagination, filtering, or sorting parameters.</response>
    /// <response code="401">The request does not contain a valid access token.</response>
    /// <response code="403">The authenticated user does not have permission to manage users.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<UserSummary>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<UserSummary>>>> GetPagedUsers(
        [FromQuery] GetPagedUsersQuery request,
        CancellationToken ct = default)
    {
        var result = await sender.Send(request, ct);

        return FromPagedResult(
            result,
            request.PageNumber,
            request.PageSize,
            UserMessages.UsersRetrievedSuccessfully);
    }

    /// <summary>
    /// Retrieves the details of a specific user, including the user's roles and lockout status.
    /// </summary>
    /// <param name="id">The unique identifier of the user.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the operation to complete.</param>
    /// <returns>An API response containing the requested user's details.</returns>
    /// <response code="200">The user details were retrieved successfully.</response>
    /// <response code="401">The request does not contain a valid access token.</response>
    /// <response code="403">The authenticated user does not have permission to manage users.</response>
    /// <response code="404">The specified user was not found.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<UserDetails>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserDetails>>> GetUserDetails(
        [FromRoute] Guid id,
        CancellationToken ct = default)
    {
        var result = await sender.Send(new GetUserDetailsQuery(id), ct);

        if (result.IsFailure)
            return Problem(result);

        return Success(result.Value, UserMessages.UserRetrievedSuccessfully);
    }

    /// <summary>
    /// Grants the Admin role to a specified user.
    /// </summary>
    /// <param name="id">The unique identifier of the user who will receive the Admin role.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the operation to complete.</param>
    /// <returns>An API response indicating whether the role was granted successfully.</returns>
    /// <response code="200">The Admin role was granted successfully.</response>
    /// <response code="400">The role assignment could not be completed.</response>
    /// <response code="401">The request does not contain a valid access token.</response>
    /// <response code="403">The authenticated user is not authorized to manage administrative roles.</response>
    /// <response code="404">The specified user was not found.</response>
    [HttpPut("{id:guid}/grant-admin")]
    [Authorize(Roles = Roles.SuperAdmin)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GrantAdminRoleToUser(
        [FromRoute] Guid id,
        CancellationToken ct = default)
    {
        var result = await sender.Send(new GrantAdminRoleCommand(id), ct);

        if (result.IsFailure)
            return Problem(result);

        return Success(UserMessages.RoleUpdatedSuccessfully);
    }

    /// <summary>
    /// Revokes the Admin role from a specified user.
    /// </summary>
    /// <param name="id">The unique identifier of the user whose Admin role will be revoked.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the operation to complete.</param>
    /// <returns>An API response indicating whether the role was revoked successfully.</returns>
    /// <response code="200">The Admin role was revoked successfully.</response>
    /// <response code="400">The role removal could not be completed.</response>
    /// <response code="401">The request does not contain a valid access token.</response>
    /// <response code="403">The authenticated user is not authorized to manage administrative roles.</response>
    /// <response code="404">The specified user was not found.</response>
    [HttpDelete("{id:guid}/revoke-admin")]
    [Authorize(Roles = Roles.SuperAdmin)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RevokeAdminRoleFromUser(
        [FromRoute] Guid id,
        CancellationToken ct = default)
    {
        var result = await sender.Send(new RevokeAdminRoleCommand(id), ct);

        if (result.IsFailure)
            return Problem(result);

        return Success(UserMessages.RoleRemovedSuccessfully);
    }

    /// <summary>
    /// Administratively locks a user's account and revokes the user's active sessions.
    /// </summary>
    /// <param name="id">The unique identifier of the user whose account will be locked.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the operation to complete.</param>
    /// <returns>An API response indicating whether the account was locked successfully.</returns>
    /// <response code="200">The user's account was locked successfully.</response>
    /// <response code="400">The request is invalid or the lockout operation failed validation.</response>
    /// <response code="401">The request does not contain a valid access token.</response>
    /// <response code="403">The operation is forbidden, including attempts to modify the current user's account or lock a SuperAdmin account.</response>
    /// <response code="404">The specified user was not found.</response>
    [HttpPost("{id:guid}/lock")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> LockUser(
        [FromRoute] Guid id,
        CancellationToken ct = default)
    {
        var result = await sender.Send(new SetUserLockCommand(id, Locked: true), ct);

        if (result.IsFailure)
            return Problem(result);

        return Success(UserMessages.UserLockedSuccessfully);
    }

    /// <summary>
    /// Removes the administrative lock from a user's account.
    /// </summary>
    /// <param name="id">The unique identifier of the user whose account will be unlocked.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the operation to complete.</param>
    /// <returns>An API response indicating whether the account was unlocked successfully.</returns>
    /// <response code="200">The user's account was unlocked successfully.</response>
    /// <response code="400">The request is invalid or the lockout operation failed validation.</response>
    /// <response code="401">The request does not contain a valid access token.</response>
    /// <response code="403">The operation is forbidden, including attempts to modify the current user's own account.</response>
    /// <response code="404">The specified user was not found.</response>
    [HttpPost("{id:guid}/unlock")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UnlockUser(
        [FromRoute] Guid id,
        CancellationToken ct = default)
    {
        var result = await sender.Send(new SetUserLockCommand(id, Locked: false), ct);

        if (result.IsFailure)
            return Problem(result);

        return Success(UserMessages.UserUnlockedSuccessfully);
    }
}