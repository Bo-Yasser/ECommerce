namespace ECommerce.UseCases.Common.Models;

public sealed record UserDetails(
    Guid UserId,
    string Email,
    string? DisplayName,
    bool EmailConfirmed,
    bool IsLockedOut,
    DateTimeOffset? LockoutEnd,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    IReadOnlyList<string> Roles);
