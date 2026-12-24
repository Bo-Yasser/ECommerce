using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;

namespace ECommerce.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public const int MaxTokenHashLength = 64;
    public const int MaxTokenLength = 32;
    public string TokenHash { get; private set; } = null!;
    public DateTimeOffset ExpiresOn { get; private set; }
    public DateTimeOffset? RevokedOn { get; private set; }

    public Guid UserId { get; private set; }

    public byte[] RowVersion { get; private set; } = [];
    public bool IsExpired => DateTimeOffset.UtcNow >= ExpiresOn;

    public bool IsActive => RevokedOn == null && !IsExpired && !IsDeleted;

    public Guid SessionId { get; private set; }
    private RefreshToken() { }

    private RefreshToken(
        string tokenHash,
        DateTimeOffset expiresOn,
        Guid userId,
        Guid sessionId)
    {
        Id = Guid.NewGuid();
        TokenHash = tokenHash;
        ExpiresOn = expiresOn;
        UserId = userId;
        SessionId = sessionId;

    }

    public static Result<RefreshToken> Create(
        string tokenHash,
        DateTimeOffset expiresOn,
        Guid userId,
        Guid sessionId)
    {
        var refreshToken = new RefreshToken();

        var setTokenResult = refreshToken.SetToken(tokenHash);
        if (setTokenResult.IsFailure)
            return Result<RefreshToken>.Failure(setTokenResult.Error!);

        var setuserIdAndSessionIdResult = refreshToken.SetUserIdAndSessionId(userId, sessionId);
        if (setuserIdAndSessionIdResult.IsFailure)
            return Result<RefreshToken>.Failure(setuserIdAndSessionIdResult.Error!);

        refreshToken.ExpiresOn = expiresOn;

        return Result<RefreshToken>.Success(refreshToken);
    }


    public void Revoke()
    {
        RevokedOn = DateTimeOffset.UtcNow;
    }
    private Result SetToken(string tokenHash)
    {
        if (string.IsNullOrWhiteSpace(tokenHash))
            return Result.Failure(RefreshTokenErrors.InvalidRefreshToken);

        tokenHash = tokenHash.Trim();

        if(tokenHash.Length > MaxTokenHashLength)
            return Result.Failure(RefreshTokenErrors.TokenHashLengthExceeded);

        TokenHash = tokenHash;
        return Result.Success();
    }
    private Result SetUserIdAndSessionId(Guid userId, Guid sessionId)
    {
        if (userId == Guid.Empty)
            return Result.Failure(RefreshTokenErrors.InvalidUserId);

        if (sessionId == Guid.Empty)
            return Result.Failure(RefreshTokenErrors.InvalidSessionId);

        UserId = userId;
        SessionId = sessionId;

        return Result.Success();
    }
}