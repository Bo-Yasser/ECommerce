using FluentValidation;

namespace ECommerce.UseCases.Features.Users.Commands.SetDefaultUserAddress;

public sealed class SetDefaultUserAddressCommandValidator : AbstractValidator<SetDefaultUserAddressCommand>
{
    public SetDefaultUserAddressCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Address Id is required.");
    }
}
