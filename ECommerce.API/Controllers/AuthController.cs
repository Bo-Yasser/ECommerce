using ECommerce.API.Constants;
using ECommerce.API.Contracts.Requests.Auth;
using ECommerce.API.Contracts.Responses;
using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.UseCases.Common.Options;
using ECommerce.UseCases.Features.Auth.Commands.ConfirmEmail;
using ECommerce.UseCases.Features.Auth.Commands.ForgotPassword;
using ECommerce.UseCases.Features.Auth.Commands.Login;
using ECommerce.UseCases.Features.Auth.Commands.LogoutOtherDevices;
using ECommerce.UseCases.Features.Auth.Commands.Refresh;
using ECommerce.UseCases.Features.Auth.Commands.Register;
using ECommerce.UseCases.Features.Auth.Commands.ResendOtp;
using ECommerce.UseCases.Features.Auth.Commands.ResetPassword;
using ECommerce.UseCases.Features.Auth.Commands.RevokeToken;
using ECommerce.UseCases.Features.Auth.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ECommerce.API.Controllers;

/// <summary>
/// Manages authentication, registration, and session control endpoints.
/// </summary>
public class AuthController(ISender sender, IOptions<JwtSettings> options) : ApiControllerBase
{
    private readonly JwtSettings _jwtSettings = options.Value;

    private const string AccessTokenCookie = "X-Access-Token";
    private const string RefreshTokenCookie = "X-Refresh-Token";
    private string ApiVersionPath => $"/api/v{(HttpContext.GetRouteValue("version")?.ToString() ?? "1.0")}";
    private string WebSessionCookiePath => $"{ApiVersionPath}/{ControllerContext.ActionDescriptor.ControllerName}/web/session";


    /// <summary>
    /// Initiates the user registration process by creating a pending user record and sending an OTP to the provided email.
    /// </summary>
    /// <param name="request">The payload containing the registration details including email, password, and name.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>An API response indicating the registration was initiated successfully.</returns>
    /// <response code="200">The registration was initiated successfully and an OTP was sent.</response>
    /// <response code="400">The request payload is invalid or malformed.</response>
    /// <response code="409">A user with the specified email already exists.</response>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterCommand request,
        CancellationToken ct = default)
    {
        var result = await sender.Send(request, ct);
        if (result.IsFailure)
            return Problem(result);

        return Success(AuthMessages.RegistrationInitiatedSuccessfully);
    }

    /// <summary>
    /// Confirms a user's email and activates the account using the OTP sent during registration.
    /// </summary>
    /// <param name="request">The payload containing the email and the verification code.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>An API response indicating the email was confirmed successfully.</returns>
    /// <response code="200">The email was confirmed and the account is activated.</response>
    /// <response code="400">The verification code is invalid, or the request payload is malformed.</response>
    /// <response code="404">No pending registration was found for the specified email.</response>
    /// <response code="409">The email has already been confirmed.</response>
    [HttpPost("confirm-email")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ConfirmEmail(
        [FromBody] ConfirmEmailCommand request,
        CancellationToken ct = default)
    {
        var result = await sender.Send(request, ct);
        if (result.IsFailure)
            return Problem(result);

        return Success(AuthMessages.EmailConfirmedSuccessfully);
    }

    /// <summary>
    /// Resends the verification OTP to the user's email with time-based rate limiting to prevent spam.
    /// </summary>
    /// <param name="request">The payload containing the email address of the pending registration.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>An API response indicating the new OTP was resent successfully.</returns>
    /// <response code="200">A new OTP was successfully sent to the email.</response>
    /// <response code="400">The request payload is invalid or the OTP request limit was exceeded.</response>
    /// <response code="404">No pending registration was found for the specified email.</response>
    /// <response code="409">The email has already been confirmed.</response>
    [HttpPost("resend-otp")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ResendOtp(
        [FromBody] ResendOtpCommand request,
        CancellationToken ct = default)
    {
        var result = await sender.Send(request, ct);
        if (result.IsFailure)
            return Problem(result);

        return Success(AuthMessages.OtpResentSuccessfully);
    }

    /// <summary>
    /// Authenticates a user for web clients, establishes a new session, and sets secure HttpOnly cookies for web clients.
    /// </summary>
    /// <param name="request">The payload containing the user's email and password.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>Returns a success message if the user is authenticated successfully.</returns>
    /// <response code="200">The user was successfully authenticated and tokens were generated.</response>
    /// <response code="400">The credentials are invalid, or the email is not confirmed.</response>
    /// <response code="404">The user account was not found.</response>
    [HttpPost("web/login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> WebLogin(
        [FromBody] LoginCommand request,
        CancellationToken ct = default)
    {
        var result = await sender.Send(request, ct);

        if (result.IsFailure)
            return Problem(result);

        AddRefreshTokenCookie(result.Value.RefreshToken);
        AddAccessTokenCookie(result.Value.AccessToken, result.Value.AccessTokenExpiration);

        return Success(AuthMessages.LoginSuccessful);
    }

    /// <summary>
    /// Authenticates a mobile client and returns the authentication tokens in the response body.
    /// </summary>
    /// <param name="request">
    /// The payload containing the user's email and password.
    /// </param>
    /// <param name="ct">
    /// A cancellation token to observe while waiting for the task to complete.
    /// </param>
    /// <returns>
    /// An API response containing the access token, refresh token, and access token expiration time.
    /// </returns>
    /// <response code="200">The user was successfully authenticated and the authentication tokens were returned.</response>
    /// <response code="400">The credentials are invalid, or the user's email has not been confirmed.</response>
    /// <response code="404">The user account was not found.</response>
    [HttpPost("mobile/login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> MobileLogin(
        [FromBody] LoginCommand request,
        CancellationToken ct = default)
    {
        var result = await sender.Send(request, ct);

        if (result.IsFailure)
            return Problem(result);

        return Success(result.Value, AuthMessages.LoginSuccessful);
    }

    /// <summary>
    /// Renews a web session using the refresh token stored in an HttpOnly cookie. On success, sets the renewed access and refresh tokens as cookies.
    /// The token values are not returned in the response body.
    /// </summary>
    /// <param name="ct">
    /// A cancellation token to observe while waiting for the task to complete.
    /// </param>
    /// <returns>
    /// An API response indicating whether the web session was successfully renewed.
    /// </returns>
    /// <response code="200">The session was successfully renewed and the authentication cookies were updated.</response>
    /// <response code="400">The refresh request could not be processed.</response>
    /// <response code="401">The refresh token is missing, invalid, expired, or revoked.</response>
    [HttpPost("web/session/refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> WebRefresh(CancellationToken ct = default)
    {
        var token = Request.Cookies[RefreshTokenCookie];

        if (string.IsNullOrWhiteSpace(token))
            return Problem(Result.Failure(AuthErrors.InvalidRefreshToken));

        var result = await sender.Send(new RefreshCommand(token), ct);

        if (result.IsFailure)
        {
            DeleteRefreshTokenCookie();
            DeleteAccessTokenCookie();
            return Problem(result);
        }

        AddRefreshTokenCookie(result.Value.RefreshToken);
        AddAccessTokenCookie(result.Value.AccessToken, result.Value.AccessTokenExpiration);

        return Success(AuthMessages.TokenRefreshedSuccessfully);
    }


    /// <summary>
    /// Renews a mobile session using the refresh token provided in the request body.
    /// On success, returns the renewed access token, refresh token,
    /// and access token expiration time in the response body.
    /// </summary>
    /// <param name="request">
    /// The payload containing the refresh token.
    /// </param>
    /// <param name="ct">
    /// A cancellation token to observe while waiting for the task to complete.
    /// </param>
    /// <returns>
    /// An API response containing the renewed authentication tokens.
    /// </returns>
    /// <response code="200">The session was successfully renewed and new authentication tokens were returned.</response>
    /// <response code="400">The request body is missing or malformed.</response>
    /// <response code="401">The refresh token is missing, invalid, expired, or revoked.</response>
    [HttpPost("mobile/session/refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> MobileRefresh(
            [FromBody] RefreshTokenRequest request,
            CancellationToken ct = default)
    {
        var token = request.Token;

        if (string.IsNullOrWhiteSpace(token))
            return Problem(Result.Failure(AuthErrors.InvalidRefreshToken));

        var result = await sender.Send(new RefreshCommand(token), ct);

        if (result.IsFailure)
            return Problem(result);

        return Success(result.Value, AuthMessages.TokenRefreshedSuccessfully);
    }


    /// <summary>
    /// Revokes the current session for web clients, signs the user out, and clears the authentication cookies.
    /// </summary>
    /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>An API response indicating successful logout.</returns>
    /// <response code="200">The session was successfully revoked and cookies were cleared.</response>
    [HttpPost("web/session/logout")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> WebLogout(CancellationToken ct = default)
    {
        var token = Request.Cookies[RefreshTokenCookie];

        if (!string.IsNullOrWhiteSpace(token))
        {
            await sender.Send(new RevokeTokenCommand(token), ct);
        }

        DeleteRefreshTokenCookie();
        DeleteAccessTokenCookie();

        return Success(AuthMessages.LogoutSuccessful);
    }

    /// <summary>
    /// Attempts to revoke the refresh token provided by the mobile client.
    /// This endpoint does not require a valid access token and does not manage authentication cookies.
    /// </summary>
    /// <param name="request">
    /// The payload containing the refresh token to revoke.
    /// </param>
    /// <param name="ct">
    /// A cancellation token to observe while waiting for the task to complete.
    /// </param>
    /// <returns>
    /// An API response indicating that the logout operation completed.
    /// </returns>
    /// <response code="200">The logout operation completed, whether or not an active refresh token was revoked.</response>
    /// <response code="400">The request body is missing or malformed. </response>
    [HttpPost("mobile/session/logout")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> MobileLogout(
            [FromBody] RefreshTokenRequest request,
            CancellationToken ct = default)
    {
        var token = request.Token;

        if (!string.IsNullOrWhiteSpace(token))
        {
            await sender.Send(new RevokeTokenCommand(token), ct);
        }

        return Success(AuthMessages.LogoutSuccessful);
    }

    /// <summary>
    /// Revokes all active sessions other than the current session
    /// for the authenticated user.
    /// </summary>
    /// <param name="ct">
    /// A cancellation token to observe while waiting for the operation to complete.
    /// </param>
    /// <returns>
    /// An API response indicating that all other active sessions
    /// were revoked successfully.
    /// </returns>
    /// <response code="200">All other active sessions were revoked successfully.</response>
    /// <response code="401">The request does not contain a valid access token.</response>
    [HttpPost("sessions/logout-other-devices")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> LogoutOtherDevices(CancellationToken ct = default)
    {
        var result = await sender.Send(new LogoutOtherDevicesCommand(), ct);

        if(result.IsFailure)
            return Problem(result);

        return Success(AuthMessages.LogoutOtherDevicesSuccessful);
    }

    /// <summary>
    /// Initiates the password recovery process by generating a one-time verification
    /// code and sending it to the user's email address when applicable.
    /// The response does not reveal whether the email address belongs to an account.
    /// </summary>
    /// <param name="request">
    /// The payload containing the email address associated with the account.
    /// </param>
    /// <param name="ct">
    /// A cancellation token to observe while waiting for the operation to complete.
    /// </param>
    /// <returns>
    /// A generic API response indicating that the password recovery request was received.
    /// </returns>
    /// <response code="200">
    /// The password recovery request was processed. The response does not confirm whether an account exists or whether an email was sent.</response>
    /// <response code="400">The request payload is invalid or malformed.</response>
    /// <response code="500">An unexpected server error occurred while processing the request.</response>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ForgotPassword(
        [FromBody] ForgotPasswordCommand request,
        CancellationToken ct = default)
    {
        var result = await sender.Send(request, ct);

        if(result.IsFailure)
            return Problem(result);

        return Success(AuthMessages.PasswordResetRequestReceived);
    }

    /// <summary>
    /// Resets a user's password after validating the one-time verification code
    /// sent to the user's email address. All active sessions are revoked after
    /// a successful password reset.
    /// </summary>
    /// <param name="request">
    /// The payload containing the email address, verification code, and new password.
    /// </param>
    /// <param name="ct">
    /// A cancellation token to observe while waiting for the operation to complete.
    /// </param>
    /// <returns>
    /// An API response indicating that the password was reset successfully.
    /// </returns>
    /// <response code="200">The password was reset successfully and all active sessions were revoked.</response>
    /// <response code="400">The verification code is invalid or expired, the account is locked out, or the new password does not satisfy the password policy.</response>
    /// <response code="404">The account could not be found while processing a valid reset request.</response>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ResetPassword(
        [FromBody] ResetPasswordCommand request,
        CancellationToken ct = default)
    {
        var result = await sender.Send(request, ct);

        if (result.IsFailure)
            return Problem(result);

        DeleteAccessTokenCookie();
        DeleteRefreshTokenCookie();

        return Success(AuthMessages.PasswordResetSuccessfully);
    }

    private void AddAccessTokenCookie(string accessToken, DateTimeOffset accessTokenExpiration)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = ApiVersionPath,
            Expires = accessTokenExpiration
        };

        Response.Cookies.Append(AccessTokenCookie, accessToken, cookieOptions);
    }
    private void AddRefreshTokenCookie(string refreshToken)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,

            Path = WebSessionCookiePath,

            Expires = DateTimeOffset.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays)
        };

        Response.Cookies.Append(RefreshTokenCookie, refreshToken, cookieOptions);
    }
    private void DeleteAccessTokenCookie()
    {
        Response.Cookies.Delete(AccessTokenCookie, new CookieOptions { Path = ApiVersionPath });
    }
    private void DeleteRefreshTokenCookie()
    {
        Response.Cookies.Delete(RefreshTokenCookie, new CookieOptions
        {
            Path = WebSessionCookiePath,
            Secure = true,
            HttpOnly = true,
            SameSite = SameSiteMode.Strict
        });
    }
}