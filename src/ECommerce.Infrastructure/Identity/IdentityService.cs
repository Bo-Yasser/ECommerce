using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Constants;
using ECommerce.UseCases.Common.Enums;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Common.Pagination;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Identity;

public class IdentityService(
    UserManager<ApplicationUser> userManager,
    IdentityStoreDbContext dbContext,
    IUserSessionService userSessionService) : IIdentityService
{
    public string HashPassword(string plainPassword)
    {
        var dummyUser = new ApplicationUser();
        return userManager.PasswordHasher.HashPassword(dummyUser, plainPassword);
    }
    public async Task<Result<IdentityUserInfo>> CreateVerifiedUserAsync(
        string email, 
        string preHashedPassword, 
        string? displayName,
        CancellationToken cancellationToken = default)
    {
        if (await EmailExistsAsync(email))
        {
            return Result<IdentityUserInfo>.Failure(IdentityErrors.EmailAlreadyExists);
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            DisplayName = displayName,
            PasswordHash = preHashedPassword,
            EmailConfirmed = true
        };

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var createResult = await userManager.CreateAsync(user);
        if (!createResult.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            if (createResult.Errors.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName"))
            {
                return Result<IdentityUserInfo>.Failure(IdentityErrors.EmailAlreadyExists);
            }

            var errorMessage = string.Join(", ", createResult.Errors.Select(e => e.Description));
            return Result<IdentityUserInfo>.Failure(IdentityErrors.CreateFailed(errorMessage));
        }

        var addToRoleResult = await userManager.AddToRoleAsync(user, Roles.User);
        if (!addToRoleResult.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);

            var errorMessage = string.Join(", ", addToRoleResult.Errors.Select(e => e.Description));
            return Result<IdentityUserInfo>.Failure(IdentityErrors.UpdateFailed(errorMessage));
        }

        var securityStamp = await userManager.GetSecurityStampAsync(user);

        await transaction.CommitAsync(cancellationToken);

        return Result<IdentityUserInfo>.Success(
            new IdentityUserInfo(
                user.Id,
                user.Email,
                user.DisplayName,
                securityStamp));

    }

    public async Task<Result<IdentityUserInfo>> ValidateCredentialsAsync(
        string email,
        string password)
    {
        var user = await userManager.FindByEmailAsync(email);
        if(user is null)
            return Result<IdentityUserInfo>.Failure(AuthErrors.InvalidCredentials);

        if (await userManager.IsLockedOutAsync(user))
            return Result<IdentityUserInfo>.Failure(AuthErrors.AccountLocked);

        var isValid = await userManager.CheckPasswordAsync(user, password);
        if (!isValid)
        {
            var incrementFailedAccessResult =  await userManager.AccessFailedAsync(user);
            if (!incrementFailedAccessResult.Succeeded)
            {
                var errorMessage = string.Join(", ", incrementFailedAccessResult.Errors.Select(e => e.Description));
                return Result<IdentityUserInfo>.Failure(IdentityErrors.UpdateFailed(errorMessage));
            }

            return await userManager.IsLockedOutAsync(user)
                ? Result<IdentityUserInfo>.Failure(AuthErrors.AccountLocked)
                : Result<IdentityUserInfo>.Failure(AuthErrors.InvalidCredentials);
        }

        if (!user.EmailConfirmed)
            return Result<IdentityUserInfo>.Failure(AuthErrors.EmailNotConfirmed);

        var resetFailedCountResult = await userManager.ResetAccessFailedCountAsync(user);

        if (!resetFailedCountResult.Succeeded)
        {
            var errorMessage = string.Join(", ", resetFailedCountResult.Errors.Select(e => e.Description));

            return Result<IdentityUserInfo>.Failure(IdentityErrors.UpdateFailed(errorMessage));
        }

        var securityStamp = await userManager.GetSecurityStampAsync(user);

        return Result<IdentityUserInfo>.Success(
            new IdentityUserInfo(
                user.Id,
                user.Email!,
                user.DisplayName,
                securityStamp));

    }


    public async Task<Result<IdentityUserInfo>> GetUserByEmailAsync(string email)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
            return Result<IdentityUserInfo>.Failure(IdentityErrors.UserNotFound);

        var securityStamp = await userManager.GetSecurityStampAsync(user);

        return Result<IdentityUserInfo>.Success(
            new IdentityUserInfo(
                user.Id,
                user.Email!,
                user.DisplayName,
                securityStamp));
    }

    public async Task<Result<IdentityUserInfo>> GetUserByIdAsync(Guid userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return Result<IdentityUserInfo>.Failure(IdentityErrors.UserNotFound);

        var securityStamp = await userManager.GetSecurityStampAsync(user);

        return Result<IdentityUserInfo>.Success(
            new IdentityUserInfo(
                user.Id,
                user.Email!,
                user.DisplayName,
                securityStamp));
    }

    public async Task<Result<IdentityUserInfo>> UpdateProfileAsync(
        Guid userId,
        string? displayName)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return Result<IdentityUserInfo>.Failure(IdentityErrors.UserNotFound);

        user.DisplayName = string.IsNullOrWhiteSpace(displayName) 
            ? user.DisplayName 
            : displayName.Trim();

        var result = await userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            var message = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result<IdentityUserInfo>.Failure(IdentityErrors.UpdateFailed(message));
        }
        
        var securityStamp = await userManager.GetSecurityStampAsync(user);

        return Result<IdentityUserInfo>.Success(
            new IdentityUserInfo(
                user.Id,
                user.Email!,
                user.DisplayName,
                securityStamp));
    }

    public async Task<IReadOnlyList<string>> GetRolesAsync(Guid userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return [];

        var roles = await userManager.GetRolesAsync(user);
        return roles.ToList();
    }

    public async Task<Result> AddToRoleAsync(
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return Result.Failure(IdentityErrors.UserNotFound);

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        if (await userManager.IsInRoleAsync(user, role))
        {
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }


        var result = await userManager.AddToRoleAsync(user, role);

        if (!result.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);

            var message = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Failure(IdentityErrors.UpdateFailed(message));
        }

        var revokeResult = await userSessionService.RevokeAllSessionsAsync(user.Id, cancellationToken);
        if(revokeResult.IsFailure)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(revokeResult.Error!);
        }

        await transaction.CommitAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RemoveFromRoleAsync(
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return Result.Failure(IdentityErrors.UserNotFound);

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }


        var result = await userManager.RemoveFromRoleAsync(user, role);
        if (!result.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);

            var message = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Failure(IdentityErrors.UpdateFailed(message));
        }

        var revokeResult = await userSessionService.RevokeAllSessionsAsync(user.Id, cancellationToken);
        if (revokeResult.IsFailure)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(revokeResult.Error!);
        }

        await transaction.CommitAsync(cancellationToken);
        return Result.Success();
    }
    public async Task<bool> EmailExistsAsync(string email)
    {
        var user = await userManager.FindByEmailAsync(email);
        return user is not null;
    }

    public async Task<bool> CheckPasswordAsync(string email, string password)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
            return false;

        return await userManager.CheckPasswordAsync(user, password);
    }

    public async Task<Result> ResetPasswordAsync(
        Guid userId,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            return Result.Failure(IdentityErrors.UserNotFound);

        var isAdministrativelyLocked =
            user.LockoutEnabled &&
            user.LockoutEnd == DateTimeOffset.MaxValue;

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);

        var resetResult = await userManager.ResetPasswordAsync(
            user,
            resetToken,
            newPassword);

        if (!resetResult.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);

            var message = string.Join(", ", resetResult.Errors.Select(e => e.Description));

            return Result.Failure(IdentityErrors.Validation(message));
        }

        var revokeResult = await userSessionService.RevokeAllSessionsAsync(
            userId,
            cancellationToken);

        if (revokeResult.IsFailure)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(revokeResult.Error!);
        }

        var disableLockoutResult = await userManager.ResetAccessFailedCountAsync(user);
        if (!disableLockoutResult.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            var message = string.Join(", ", disableLockoutResult.Errors.Select(e => e.Description));

            return Result.Failure(IdentityErrors.UpdateFailed(message));
        }


        if (!isAdministrativelyLocked)
        {
            var lockoutEndDateResult = await userManager.SetLockoutEndDateAsync(user, null);

            if (!lockoutEndDateResult.Succeeded)
            {
                await transaction.RollbackAsync(cancellationToken);

                var message = string.Join(", ", lockoutEndDateResult.Errors.Select(e => e.Description));

                return Result.Failure(IdentityErrors.UpdateFailed(message));
            }
        }

        await transaction.CommitAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> ChangePasswordAsync(
        Guid userId,
        Guid currentSessionId,
        string currentPassword,
        string newPassword,
        bool revokeOtherSessions = false,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return Result.Failure(IdentityErrors.UserNotFound);

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var changeResult = await userManager.ChangePasswordAsync(
            user,
            currentPassword,
            newPassword);

        if (!changeResult.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            var message = string.Join(", ", changeResult.Errors.Select(e => e.Description));

            return Result.Failure(IdentityErrors.Validation(message));
        }

        if (revokeOtherSessions)
        {
            var revokeResult = await userSessionService.RevokeOtherSessionsAsync(
                userId,
                currentSessionId,
                cancellationToken);

            if (revokeResult.IsFailure)
            {
                await transaction.RollbackAsync(cancellationToken);
                return Result.Failure(revokeResult.Error!);
            }
        }

        await transaction.CommitAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> SetLockoutAsync(
        Guid userId,
        bool lockedOut,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return Result.Failure(IdentityErrors.UserNotFound);

        if (lockedOut && await userManager.IsInRoleAsync(user, Roles.SuperAdmin))
            return Result.Failure(IdentityErrors.CannotLockSuperAdmin);

        var isAdministrativelyLocked =
            user.LockoutEnabled &&
            user.LockoutEnd == DateTimeOffset.MaxValue;

        if (lockedOut && isAdministrativelyLocked)
            return Result.Success();

        var isAlreadyUnlocked =
            user.LockoutEnabled &&
            user.LockoutEnd is null &&
            user.AccessFailedCount == 0;

        if (!lockedOut && isAlreadyUnlocked)
            return Result.Success();

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var lockoutResult = await userManager.SetLockoutEnabledAsync(user, true);
        if (!lockoutResult.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            var message = string.Join(", ", lockoutResult.Errors.Select(e => e.Description));

            return Result.Failure(IdentityErrors.UpdateFailed(message));

        }

        var lockoutEndDateResult = await userManager.SetLockoutEndDateAsync(user, lockedOut ? DateTimeOffset.MaxValue : null);

        if (!lockoutEndDateResult.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            var message = string.Join(", ", lockoutEndDateResult.Errors.Select(e => e.Description));

            return Result.Failure(IdentityErrors.UpdateFailed(message));
        }

        if (lockedOut)
        {
            var revokeResult = await userSessionService.RevokeAllSessionsAsync(
                userId,
                cancellationToken);

            if (revokeResult.IsFailure)
            {
                await transaction.RollbackAsync(cancellationToken);
                return Result.Failure(revokeResult.Error!);
            }
        }

        if (!lockedOut)
        {
            var disableLockoutResult = await userManager.ResetAccessFailedCountAsync(user);
            if (!disableLockoutResult.Succeeded)
            {
                await transaction.RollbackAsync(cancellationToken);
                var message = string.Join(", ", disableLockoutResult.Errors.Select(e => e.Description));

                return Result.Failure(IdentityErrors.UpdateFailed(message));
            }
        }

        await transaction.CommitAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<PagedResult<UserSummary>> GetPagedUsersAsync(
        int pageNumber,
        int pageSize,
        UserFilter? filters,
        UserSortField sortBy = UserSortField.CreatedAt,
        bool sortDescending = true,
        CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;

        IQueryable<ApplicationUser> query =
            userManager.Users.AsNoTracking();

        if(filters is not null)
        {
            // Search by email or display name.
            if (!string.IsNullOrWhiteSpace(filters.Search))
            {
                var search = filters.Search.Trim();

                query = query.Where(u =>
                    (u.Email != null && u.Email.Contains(search)) ||
                    (u.DisplayName != null && u.DisplayName.Contains(search)));
            }

            // Filter by role without loading users into memory.
            if (!string.IsNullOrWhiteSpace(filters.Role))
            {
                var normalizedRole = userManager.NormalizeName(filters.Role.Trim());

                query = query.Where(u =>
                    dbContext.UserRoles.Any(userRole =>
                        userRole.UserId == u.Id &&
                        dbContext.Roles.Any(role =>
                            role.Id == userRole.RoleId &&
                            role.NormalizedName == normalizedRole)));
            }

            // Filter by the user's current lockout status.
            if (filters.IsLockedOut == true)
            {
                query = query.Where(u =>
                    u.LockoutEnabled &&
                    u.LockoutEnd.HasValue &&
                    u.LockoutEnd.Value > now);
            }
            else if (filters.IsLockedOut == false)
            {
                query = query.Where(u =>
                    !u.LockoutEnabled ||
                    !u.LockoutEnd.HasValue ||
                    u.LockoutEnd.Value <= now);
            }

            // Filter by account creation time.
            if (filters.CreatedFrom.HasValue)
            {
                var createdFrom = filters.CreatedFrom.Value;

                query = query.Where(u => u.CreatedAt >= createdFrom);
            }

            if (filters.CreatedTo.HasValue)
            {
                var createdTo = filters.CreatedTo.Value;

                query = query.Where(u => u.CreatedAt <= createdTo);
            }

        }
        // Count after applying filters but before pagination.
        var totalCount = await query.CountAsync(cancellationToken);

        // Apply an allow-listed sort field and a deterministic tie-breaker.
        IOrderedQueryable<ApplicationUser> orderedQuery =
            (sortBy, sortDescending) switch
            {
                (UserSortField.CreatedAt, true) =>
                    query.OrderByDescending(u => u.CreatedAt),

                (UserSortField.CreatedAt, false) =>
                    query.OrderBy(u => u.CreatedAt),

                (UserSortField.UpdatedAt, true) =>
                    query.OrderByDescending(u => u.UpdatedAt),

                (UserSortField.UpdatedAt, false) =>
                    query.OrderBy(u => u.UpdatedAt),

                (UserSortField.Email, true) =>
                    query.OrderByDescending(u => u.Email),

                (UserSortField.Email, false) =>
                    query.OrderBy(u => u.Email),

                (UserSortField.DisplayName, true) =>
                    query.OrderByDescending(u => u.DisplayName),

                (UserSortField.DisplayName, false) =>
                    query.OrderBy(u => u.DisplayName),

                _ => query.OrderByDescending(u => u.CreatedAt)
            };

        orderedQuery = orderedQuery.ThenBy(u => u.Id);

        var users = await orderedQuery
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new UserSummary(
                u.Id,
                u.Email!,
                u.DisplayName,
                u.EmailConfirmed,
                u.LockoutEnabled &&
                    u.LockoutEnd.HasValue &&
                    u.LockoutEnd.Value > now,
                u.CreatedAt,
                u.UpdatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<UserSummary>(users, totalCount);
    }

    public async Task<Result<UserDetails>> GetUserDetailsAsync(Guid userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return Result<UserDetails>.Failure(IdentityErrors.UserNotFound);

        var roles = await userManager.GetRolesAsync(user);
        var isLockedOut = await userManager.IsLockedOutAsync(user);

        return Result<UserDetails>.Success(new UserDetails(
            user.Id,
            user.Email!,
            user.DisplayName,
            user.EmailConfirmed,
            isLockedOut,
            user.LockoutEnd,
            user.CreatedAt,
            user.UpdatedAt,
            roles.ToList()));
    }
}
