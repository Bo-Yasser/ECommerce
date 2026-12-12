using FluentValidation;

namespace ECommerce.UseCases.Features.AdminUsers.Queries.GetUserDetails;

public sealed class GetUserDetailsQueryValidator : AbstractValidator<GetUserDetailsQuery>
{
    public GetUserDetailsQueryValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User Id is required.");
    }
}
