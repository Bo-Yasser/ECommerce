using ECommerce.Domain.Common;
using MediatR;

namespace ECommerce.UseCases.Features.AdminUsers.Commands.SetUserLock;

public sealed record SetUserLockCommand(Guid UserId, bool Locked) : IRequest<Result>;
