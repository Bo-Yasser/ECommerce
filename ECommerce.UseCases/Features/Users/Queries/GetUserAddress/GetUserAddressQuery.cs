using ECommerce.Domain.Common;
using ECommerce.UseCases.Features.Users.Responses;
using MediatR;

namespace ECommerce.UseCases.Features.Users.Queries.GetUserAddress;

public sealed record GetUserAddressQuery(Guid Id) : IRequest<Result<UserAddressResponse>>;
