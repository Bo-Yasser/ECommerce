using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Features.Users.Specifications;
using MediatR;

namespace ECommerce.UseCases.Features.Users.Commands.SetDefaultUserAddress;

public sealed class SetDefaultUserAddressCommandHandler(
    ICurrentUserService currentUser,
    IRepository<UserAddress> addressRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<SetDefaultUserAddressCommand, Result>
{
    public async Task<Result> Handle(SetDefaultUserAddressCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            return Result.Failure(AuthErrors.InvalidCredentials);

        var userId = currentUser.UserId.Value;

        var address = await addressRepository.FirstOrDefaultAsync(
            new UserAddressByIdSpecification(request.Id, userId),
            cancellationToken);

        if (address is null)
            return Result.Failure(UserAddressErrors.NotFound);

        if (address.IsDefault)
            return Result.Success();

        await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            await RevokeOldDefaultAddressAsync(userId, cancellationToken);

            address.SetDefaultStatus();
            addressRepository.Update(address);

            await unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result.Success();
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(CancellationToken.None);
            throw;
        }
    }
    private async Task RevokeOldDefaultAddressAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var defaultAddresses = await addressRepository.ListAsync(
            new DefaultUserAddressesByIdSpecification(userId),
            cancellationToken);

        if (defaultAddresses is null || defaultAddresses.Count == 0) return;

        foreach (var defaultAddress in defaultAddresses)
        {
            defaultAddress.RemoveDefaultStatus();
            addressRepository.Update(defaultAddress);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
