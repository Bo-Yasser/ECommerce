using FluentValidation;

namespace ECommerce.UseCases.Features.AdminUsers.Commands.SetUserLock;

public sealed class SetUserLockCommandValidator : AbstractValidator<SetUserLockCommand>
{
    public SetUserLockCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User Id is required.");
    }
}
