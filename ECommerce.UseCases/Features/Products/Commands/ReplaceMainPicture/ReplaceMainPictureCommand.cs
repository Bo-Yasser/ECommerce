using ECommerce.Domain.Common;
using ECommerce.UseCases.Features.Products.Responses;
using MediatR;

namespace ECommerce.UseCases.Features.Products.Commands.ReplaceMainPicture;
public sealed record ReplaceMainPictureCommand(
    Guid ProductId,
    Stream Content,
    byte[] RowVersion)
    : IRequest<Result<ReplaceMainPictureResponse>>;