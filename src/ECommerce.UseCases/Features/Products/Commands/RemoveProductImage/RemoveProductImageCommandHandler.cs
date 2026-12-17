using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.ProductAggregate;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Exceptions;
using ECommerce.UseCases.Common.Images;
using ECommerce.UseCases.Features.Products.Responses;
using ECommerce.UseCases.Features.Products.Specifications;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ECommerce.UseCases.Features.Products.Commands.RemoveProductImage;

public sealed class RemoveProductImageCommandHandler(
    IRepository<Product> productsRepository,
    IImageStorage imageStorage,
    IUnitOfWork unitOfWork,
    ILogger<RemoveProductImageCommandHandler> logger) : IRequestHandler<RemoveProductImageCommand, Result<RemoveProductImageResponse>>
{
    public async Task<Result<RemoveProductImageResponse>> Handle(RemoveProductImageCommand request, CancellationToken cancellationToken)
    {
        var product = await productsRepository.FirstOrDefaultAsync(
            new ProductWithImagesByIdSpecification(request.ProductId),
            cancellationToken);

        if (product is null)
            return Result<RemoveProductImageResponse>.Failure(ProductErrors.NotFound);

        if (!product.RowVersion.SequenceEqual(request.RowVersion))
            return Result<RemoveProductImageResponse>.Failure(ProductErrors.ConcurrencyConflict);

        var image = product.Images.FirstOrDefault(image => image.Id == request.ImageId);
        if (image is null)
            return Result<RemoveProductImageResponse>.Failure(ProductErrors.ImageNotFound);

        var storageKey = image.StorageKey;

        var removeResult = product.RemoveImage(request.ImageId);
        if (removeResult.IsFailure)
            return Result<RemoveProductImageResponse>.Failure(removeResult.Error!);

        try
        {
            await unitOfWork.BeginTransactionAsync(cancellationToken);
            await unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            return Result<RemoveProductImageResponse>.Failure(ProductErrors.ConcurrencyConflict);
        }

        // Database removal is committed first. A provider outage must not leave
        // a product response pointing to an asset that was already destroyed.
        // A failed remote cleanup is logged for manual reconciliation.
        if (!string.IsNullOrWhiteSpace(storageKey))
        {
            try
            {
                await imageStorage.DeleteAsync(storageKey, CancellationToken.None);
            }
            catch (Exception exception)
            {
                logger.LogError(
                    exception,
                    "Product image was removed from the database, but remote cleanup failed. StorageKey: {StorageKey}",
                    storageKey);
            }
        }

        return Result<RemoveProductImageResponse>.Success(
            new RemoveProductImageResponse(product.RowVersion));
    }
}
