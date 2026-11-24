using ECommerce.Domain.Common;
using ECommerce.UseCases.Features.Products.Responses;
using MediatR;

namespace ECommerce.UseCases.Features.Products.Commands.RemoveProductImage;

public sealed record RemoveProductImageCommand(
    Guid ProductId,
    Guid ImageId,
    byte[] RowVersion) : IRequest<Result<RemoveProductImageResponse>>;