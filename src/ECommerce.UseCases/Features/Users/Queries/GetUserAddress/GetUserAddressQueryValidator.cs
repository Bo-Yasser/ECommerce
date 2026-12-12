using FluentValidation;

namespace ECommerce.UseCases.Features.Users.Queries.GetUserAddress;

public sealed class GetUserAddressQueryValidator : AbstractValidator<GetUserAddressQuery>
{
    public GetUserAddressQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Address Id is required.");
    }
}
