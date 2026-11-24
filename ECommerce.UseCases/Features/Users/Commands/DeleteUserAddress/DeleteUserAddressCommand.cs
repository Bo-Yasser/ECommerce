using ECommerce.Domain.Common;
using MediatR;

namespace ECommerce.UseCases.Features.Users.Commands.DeleteUserAddress;

public sealed record DeleteUserAddressCommand(Guid Id) : IRequest<Result>;