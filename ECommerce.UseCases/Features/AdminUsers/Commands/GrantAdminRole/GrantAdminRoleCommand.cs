using ECommerce.Domain.Common;
using MediatR;

namespace ECommerce.UseCases.Features.AdminUsers.Commands.GrantAdminRole;

public sealed record GrantAdminRoleCommand(Guid UserId) : IRequest<Result>;
