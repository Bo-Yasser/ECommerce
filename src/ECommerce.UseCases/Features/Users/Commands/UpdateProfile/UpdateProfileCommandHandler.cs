using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Features.Users.Responses;
using MediatR;

namespace ECommerce.UseCases.Features.Users.Commands.UpdateProfile;

public sealed class UpdateProfileCommandHandler(
    ICurrentUserService currentUser,
    IIdentityService identityService) : IRequestHandler<UpdateProfileCommand, Result<UserProfileResponse>>
{
    public async Task<Result<UserProfileResponse>> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            return Result<UserProfileResponse>.Failure(AuthErrors.InvalidCredentials);

        var updateResult = await identityService.UpdateProfileAsync(
            currentUser.UserId.Value,
            request.DisplayName);

        if (updateResult.IsFailure)
            return Result<UserProfileResponse>.Failure(updateResult.Error!);

        var user = updateResult.Value;
        return Result<UserProfileResponse>.Success(
            new UserProfileResponse(user.UserId, user.Email, user.DisplayName));
    }
}
