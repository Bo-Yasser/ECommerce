using ECommerce.Domain.Common;
using ECommerce.UseCases.Features.Users.Responses;
using MediatR;

namespace ECommerce.UseCases.Features.Users.Commands.UpdateUserAddress;

public sealed record UpdateUserAddressCommand(
    Guid Id,
    string RecipientFirstName,
    string RecipientLastName,
    string PhoneNumber,
    string Country,
    string City,
    string Street,
    string PostalCode,
    bool IsDefault) : IRequest<Result<UserAddressResponse>>;
