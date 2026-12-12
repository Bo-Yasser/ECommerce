using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Features.Users.Responses;
using ECommerce.UseCases.Features.Users.Specifications;
using MediatR;

namespace ECommerce.UseCases.Features.Users.Queries.GetUserAddress;

public sealed class GetUserAddressQueryHandler(
    ICurrentUserService currentUser,
    IReadRepository<UserAddress> addressRepository) 
    : IRequestHandler<GetUserAddressQuery, Result<UserAddressResponse>>
{
    public async Task<Result<UserAddressResponse>> Handle(
        GetUserAddressQuery request,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            return Result<UserAddressResponse>.Failure(AuthErrors.InvalidCredentials);

        var address = await addressRepository.FirstOrDefaultAsync(
            new UserAddressByIdToResponseSpecification(request.Id, currentUser.UserId.Value),
            cancellationToken);

        return address is null 
            ? Result<UserAddressResponse>.Failure(UserAddressErrors.NotFound) 
            : Result<UserAddressResponse>.Success(address);
    }
}
