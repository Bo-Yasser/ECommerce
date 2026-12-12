using ECommerce.Domain.Common;
using ECommerce.UseCases.Features.Products.Responses;
using MediatR;

namespace ECommerce.UseCases.Features.Products.Commands.AddProductImage;
public sealed record AddProductImageCommand(
    Guid ProductId,
    Stream Content,
    int DisplayOrder,
    byte[] RowVersion) : IRequest<Result<AddProductImageResponse>>;