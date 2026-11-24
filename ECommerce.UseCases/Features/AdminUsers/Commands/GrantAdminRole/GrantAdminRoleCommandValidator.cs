using FluentValidation;

namespace ECommerce.UseCases.Features.AdminUsers.Commands.GrantAdminRole;

public sealed class GrantAdminRoleCommandValidator : AbstractValidator<GrantAdminRoleCommand>
{
    public GrantAdminRoleCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required.");
    }
}
