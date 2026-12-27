using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Tests.Entities;

public sealed class RefreshTokenTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithNullOrEmptyOrWhitespaceTokenHash_ReturnsInvalidRefreshTokenFailure(string? tokenHash)
    {
        // Arrange & Act
        var result = RefreshToken.Create(
            tokenHash: tokenHash!,
            expiresOn: DateTimeOffset.UtcNow.AddDays(2),
            userId: Guid.NewGuid(),
            sessionId: Guid.NewGuid());

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(RefreshTokenErrors.InvalidRefreshToken, result.Error);
    }

    [Fact]
    public void Create_WithTokenHashExceedingMaxLength_ReturnsTokenHashLengthExceededFailure()
    {
        // Arrange
        var tokenHash = new string('A', RefreshToken.MaxTokenHashLength + 1);

        // Act
        var result = RefreshToken.Create(
            tokenHash: tokenHash,
            expiresOn: DateTimeOffset.UtcNow.AddDays(2),
            userId: Guid.NewGuid(),
            sessionId: Guid.NewGuid());

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(RefreshTokenErrors.TokenHashLengthExceeded, result.Error);
    }

    [Fact]
    public void Create_WithTokenHashExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var tokenHashBeforeTrimming = " " + new string('A', RefreshToken.MaxTokenHashLength) + " ";
        var expectedTokenHash = new string('A', RefreshToken.MaxTokenHashLength);

        // Act
        var result = RefreshToken.Create(
            tokenHash: tokenHashBeforeTrimming,
            expiresOn: DateTimeOffset.UtcNow.AddDays(2),
            userId: Guid.NewGuid(),
            sessionId: Guid.NewGuid());

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedTokenHash, result.Value.TokenHash);
    }

    [Fact]
    public void Create_WithInvalidUserId_ReturnsInvalidUserIdFailure()
    {
        // Arrange
        var userId = Guid.Empty;

        // Act
        var result = RefreshToken.Create(
            tokenHash: "tokenHash",
            expiresOn: DateTimeOffset.UtcNow.AddDays(2),
            userId: userId,
            sessionId: Guid.NewGuid());

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(RefreshTokenErrors.InvalidUserId, result.Error);
    }

    [Fact]
    public void Create_WithInvalidSessionId_ReturnsInvalidSessionIdFailure()
    {
        // Arrange
        var sessionId = Guid.Empty;

        // Act
        var result = RefreshToken.Create(
            tokenHash: "tokenHash",
            expiresOn: DateTimeOffset.UtcNow.AddDays(2),
            userId: Guid.NewGuid(),
            sessionId: sessionId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(RefreshTokenErrors.InvalidSessionId, result.Error);
    }

    [Fact]
    public void Create_WithExpiredToken_ReturnsSuccessAndTokenIsInactive()
    {
        // Arrange
        var expiresOn = DateTimeOffset.UtcNow.AddDays(-1);

        // Act
        var result = RefreshToken.Create(
            tokenHash: "tokenHash",
            expiresOn: expiresOn,
            userId: Guid.NewGuid(),
            sessionId: Guid.NewGuid());

        // Assert
        Assert.True(result.IsSuccess);

        var refreshToken = result.Value;

        Assert.True(refreshToken.IsExpired);
        Assert.False(refreshToken.IsActive);
    }

    [Fact]
    public void Create_WithValidParameters_ReturnsSuccess()
    {
        // Arrange
        var tokenHash = "HashHashHash";
        var expiresOn = DateTimeOffset.UtcNow.AddDays(15);
        var userId = Guid.NewGuid();
        var sessionId = Guid.NewGuid();

        // Act
        var result = RefreshToken.Create(
            tokenHash: tokenHash,
            expiresOn: expiresOn,
            userId: userId,
            sessionId: sessionId);

        // Assert
        Assert.True(result.IsSuccess);

        var refreshToken = result.Value;

        Assert.Equal(tokenHash, refreshToken.TokenHash);
        Assert.Equal(expiresOn, refreshToken.ExpiresOn);
        Assert.Equal(userId, refreshToken.UserId);
        Assert.Equal(sessionId, refreshToken.SessionId);

        Assert.False(refreshToken.IsExpired);
        Assert.True(refreshToken.IsActive);
    }

    [Fact]
    public void Revoke_SetsRevokedOnAndMakesTokenInactive()
    {
        // Arrange
        var refreshToken = RefreshToken.Create(
            tokenHash: "tokenHash",
            expiresOn: DateTimeOffset.UtcNow.AddDays(2),
            userId: Guid.NewGuid(),
            sessionId: Guid.NewGuid()).Value;

        // Act
        refreshToken.Revoke();

        // Assert
        Assert.NotNull(refreshToken.RevokedOn);
        Assert.False(refreshToken.IsActive);
    }

}
