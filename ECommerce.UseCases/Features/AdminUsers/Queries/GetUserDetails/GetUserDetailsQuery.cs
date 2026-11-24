using ECommerce.Domain.Common;
using ECommerce.UseCases.Common.Models;
using MediatR;

namespace ECommerce.UseCases.Features.AdminUsers.Queries.GetUserDetails;

public sealed record GetUserDetailsQuery(Guid UserId) : IRequest<Result<UserDetails>>;
