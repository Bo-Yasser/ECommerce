using ECommerce.Domain.Common;
using MediatR;

namespace ECommerce.UseCases.Features.AdminUsers.Commands.RevokeAdminRole;
public sealed record RevokeAdminRoleCommand(Guid UserId) : IRequest<Result>;
