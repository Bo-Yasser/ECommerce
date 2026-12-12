using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Features.Users.Responses;
using ECommerce.UseCases.Features.Users.Specifications;
using MediatR;
using System.Net;

namespace ECommerce.UseCases.Features.Users.Commands.UpdateUserAddress;

public sealed class UpdateUserAddressCommandHandler(
    ICurrentUserService currentUser,
    IRepository<UserAddress> addressRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateUserAddressCommand, Result<UserAddressResponse>>
{
    public async Task<Result<UserAddressResponse>> Handle(UpdateUserAddressCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            return Result<UserAddressResponse>.Failure(AuthErrors.InvalidCredentials);

        var address = await addressRepository.FirstOrDefaultAsync(
            new UserAddressByIdSpecification(request.Id, currentUser.UserId.Value),
            cancellationToken);

        if (address is null)
            return Result<UserAddressResponse>.Failure(UserAddressErrors.NotFound);


        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            if (request.IsDefault && !address.IsDefault)
                await RevokeOldDefaultAddressAsync(currentUser.UserId.Value, cancellationToken);

            var updateResult = address.Update(
                request.RecipientFirstName,
                request.RecipientLastName,
                request.PhoneNumber,
                request.Country,
                request.City,
                request.Street,
                request.PostalCode,
                request.IsDefault);

            if (updateResult.IsFailure)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result<UserAddressResponse>.Failure(updateResult.Error!);
            }

            addressRepository.Update(address);
            await unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(CancellationToken.None);
            throw;
        }

        return Result<UserAddressResponse>.Success(new UserAddressResponse(
            address.Id,
            address.RecipientFirstName,
            address.RecipientLastName,
            address.PhoneNumber,
            address.Country,
            address.City,
            address.Street,
            address.PostalCode,
            address.IsDefault));
    }

    private async Task RevokeOldDefaultAddressAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var defaultAddresses = await addressRepository.ListAsync(
            new DefaultUserAddressesByIdSpecification(userId),
            cancellationToken);

        foreach (var defaultAddress in defaultAddresses)
        {
            defaultAddress.RemoveDefaultStatus();
            addressRepository.Update(defaultAddress);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
