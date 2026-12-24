using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Common.Errors;

public static class RefreshTokenErrors
{
    public static readonly Error InvalidRefreshToken =
        Error.Validation(
            "RefreshToken.InvalidRefreshToken",
            "Invalid refresh token.");

    public static readonly Error InvalidUserId =
        Error.Validation(
            "RefreshToken.InvalidUserId",
            "Invalid User Id.");

    public static readonly Error InvalidSessionId =
        Error.Validation(
            "RefreshToken.InvalidSessionId",
            "Invalid Session Id.");

    public static readonly Error InvalidExpire =
        Error.Validation(
            "RefreshToken.InvalidExpire",
            "Invalid Expiration Time.");

    public static readonly Error TokenHashLengthExceeded =
        Error.Validation(
            "RefreshToken.TokenHashLengthExceeded",
            $"RefreshToken token hash cannot exceed {RefreshToken.MaxTokenHashLength} characters.");
}