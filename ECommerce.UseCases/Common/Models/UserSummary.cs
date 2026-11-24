namespace ECommerce.UseCases.Common.Models;

public sealed record UserSummary(
    Guid UserId,
    string Email,
    string? DisplayName,
    bool EmailConfirmed,
    bool IsLockedOut,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);