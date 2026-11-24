using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Features.Users.Specifications;
using MediatR;

namespace ECommerce.UseCases.Features.Users.Commands.DeleteUserAddress;

public sealed class DeleteUserAddressCommandHandler(
    ICurrentUserService currentUser,
    IRepository<UserAddress> addressRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteUserAddressCommand, Result>
{
    public async Task<Result> Handle(DeleteUserAddressCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            return Result.Failure(AuthErrors.InvalidCredentials);

        var address = await addressRepository.FirstOrDefaultAsync(
            new UserAddressByIdSpecification(request.Id, currentUser.UserId.Value),
            cancellationToken);

        if (address is null)
            return Result.Failure(UserAddressErrors.NotFound);

        addressRepository.Delete(address);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
