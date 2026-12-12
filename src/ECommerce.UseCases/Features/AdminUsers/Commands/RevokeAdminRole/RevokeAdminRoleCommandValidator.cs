using FluentValidation;

namespace ECommerce.UseCases.Features.AdminUsers.Commands.RevokeAdminRole;

public sealed class RevokeAdminRoleCommandValidator : AbstractValidator<RevokeAdminRoleCommand>
{
    public RevokeAdminRoleCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required.");
    }
}
