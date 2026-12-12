using ECommerce.Domain.Common;
using ECommerce.UseCases.Common.Enums;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Common.Pagination;

namespace ECommerce.UseCases.Common.Interfaces;

public interface IIdentityService
{
    string HashPassword(string plainPassword);

    Task<Result<IdentityUserInfo>> CreateVerifiedUserAsync(
        string email,
        string preHashedPassword,
        string? displayName,
        CancellationToken cancellationToken = default);
    Task<Result> ResetPasswordAsync(
        Guid userId,
        string newPassword,
        CancellationToken cancellationToken = default);

    Task<Result> ChangePasswordAsync(
        Guid userId,
        Guid currentSessionId,
        string currentPassword,
        string newPassword,
        bool revokeOtherSessions = false,
        CancellationToken cancellationToken = default);
    Task<Result<IdentityUserInfo>> ValidateCredentialsAsync(
        string email,
        string password);

    Task<Result<IdentityUserInfo>> UpdateProfileAsync(
            Guid userId,
            string? displayName);
    Task<Result<IdentityUserInfo>> GetUserByEmailAsync( string email);

    Task<Result<IdentityUserInfo>> GetUserByIdAsync(Guid userId);

    Task<IReadOnlyList<string>> GetRolesAsync(Guid userId);

    Task<bool> EmailExistsAsync(string email);

    Task<Result> AddToRoleAsync(Guid userId, string role, CancellationToken cancellationToken = default);
    Task<Result> RemoveFromRoleAsync(Guid userId, string role, CancellationToken cancellationToken = default);

    Task<bool> CheckPasswordAsync(string email, string password);

    Task<Result> SetLockoutAsync(
        Guid userId,
        bool lockedOut,
        CancellationToken cancellationToken = default);
    Task<PagedResult<UserSummary>> GetPagedUsersAsync(
        int pageNumber,
        int pageSize,
        UserFilter? filters,
        UserSortField sortBy = UserSortField.CreatedAt,
        bool sortDescending = true,
        CancellationToken cancellationToken = default);

    Task<Result<UserDetails>> GetUserDetailsAsync(Guid userId);

}
