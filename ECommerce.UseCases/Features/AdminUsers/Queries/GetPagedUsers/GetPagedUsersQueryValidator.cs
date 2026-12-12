using ECommerce.Domain.Constants;
using FluentValidation;

namespace ECommerce.UseCases.Features.AdminUsers.Queries.GetPagedUsers;

public sealed class GetPagedUsersQueryValidator : AbstractValidator<GetPagedUsersQuery>
{
    private const int MaxPageSize = 100;

    public GetPagedUsersQueryValidator()
    {
        RuleFor(query => query.PageNumber)
            .GreaterThanOrEqualTo(1)
            .WithErrorCode("Users.PageNumber.Invalid")
            .WithMessage("Page number must be greater than or equal to 1.");

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, MaxPageSize)
            .WithErrorCode("Users.PageSize.Invalid")
            .WithMessage($"Page size must be between 1 and {MaxPageSize}.");

        RuleFor(query => query.SortBy)
            .IsInEnum()
            .WithErrorCode("Users.SortBy.Invalid")
            .WithMessage("Invalid users sort field.");

        RuleFor(query => query)
            .Must(query =>
            {
                var filters = query.Filters;

                return filters is null ||
                    !filters.CreatedFrom.HasValue ||
                    !filters.CreatedTo.HasValue ||
                    filters.CreatedFrom.Value <= filters.CreatedTo.Value;
            })
            .WithErrorCode("Users.CreatedRange.Invalid")
            .WithMessage(
                "CreatedFrom must be earlier than or equal to CreatedTo.");

        RuleFor(query => query.Filters)
            .Must(filters =>
                filters is null ||
                string.IsNullOrWhiteSpace(filters.Role) ||
                Roles.All.Contains(
                    filters.Role.Trim(),
                    StringComparer.OrdinalIgnoreCase))
            .WithErrorCode("Users.Role.Invalid")
            .WithMessage("Invalid user role.");

        RuleFor(query => query)
            .Must(query =>
                ((long)query.PageNumber - 1) * query.PageSize <= int.MaxValue)
            .When(query =>
                query.PageNumber >= 1 &&
                query.PageSize >= 1)
            .WithErrorCode("Users.Pagination.Offset.Invalid")
            .WithMessage("The requested page exceeds the supported range.");
    }
}