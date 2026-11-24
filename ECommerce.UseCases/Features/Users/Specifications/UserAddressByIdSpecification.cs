using ECommerce.Domain.Entities;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Features.Users.Specifications;

public sealed class UserAddressByIdSpecification : Specification<UserAddress>
{
    public UserAddressByIdSpecification(Guid addressId, Guid userId)
        => Query.Where(x => x.Id == addressId && x.UserId == userId).AsTracking();
}
