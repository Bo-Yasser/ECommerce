using ECommerce.Domain.Common;
using ECommerce.UseCases.Features.Users.Responses;
using MediatR;

namespace ECommerce.UseCases.Features.Users.Commands.UpdateProfile;

public sealed record UpdateProfileCommand(string DisplayName) : IRequest<Result<UserProfileResponse>>;
