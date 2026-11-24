using ECommerce.Domain.Common;
using MediatR;

namespace ECommerce.UseCases.Features.Users.Commands.SetDefaultUserAddress;

public sealed record SetDefaultUserAddressCommand(Guid Id) : IRequest<Result>;
