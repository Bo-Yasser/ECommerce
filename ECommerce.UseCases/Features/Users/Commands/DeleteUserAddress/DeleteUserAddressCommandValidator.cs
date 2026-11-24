using FluentValidation;

namespace ECommerce.UseCases.Features.Users.Commands.DeleteUserAddress;

public sealed class DeleteUserAddressCommandValidator : AbstractValidator<DeleteUserAddressCommand>
{
    public DeleteUserAddressCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Address Id is required.");
    }
}
