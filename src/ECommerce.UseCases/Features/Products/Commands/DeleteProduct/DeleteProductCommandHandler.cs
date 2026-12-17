using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.ProductAggregate;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Exceptions;
using ECommerce.UseCases.Common.Images;
using ECommerce.UseCases.Features.Products.Specifications;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ECommerce.UseCases.Features.Products.Commands.DeleteProduct;

public sealed class DeleteProductCommandHandler(
    IRepository<Product> productsRepository,
    IImageStorage imageStorage,
    IUnitOfWork unitOfWork,
    ILogger<DeleteProductCommandHandler> logger)
    : IRequestHandler<DeleteProductCommand, Result>
{
    public async Task<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var existingProduct = await productsRepository.FirstOrDefaultAsync(
            new ProductWithImagesByIdSpecification(request.Id),
            cancellationToken);

        if (existingProduct is null)
            return Result.Failure(ProductErrors.NotFound);

        if (!existingProduct.RowVersion.SequenceEqual(request.RowVersion))
            return Result.Failure(ProductErrors.ConcurrencyConflict);

        // Capture remote keys before removing the children from the aggregate.
        var storageKeys = existingProduct.Images
            .Select(image => image.StorageKey)
            .Append(existingProduct.MainPictureStorageKey)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        // ProductImage inherits BaseEntity and is soft-deleted by the interceptor.
        // Delete the ProductImages from the ProductImage collection in the Product mark them for the ChangeTracker as State.Deleted so the interceptor can soft delete them
        // Database cascade delete is not triggered by a soft delete of Product.
        foreach (var image in existingProduct.Images.ToArray())
            existingProduct.RemoveImage(image.Id);

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            productsRepository.Delete(existingProduct);
            await unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            return Result.Failure(ProductErrors.ConcurrencyConflict);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }

        // The database commit is authoritative. Remote cleanup is deliberately
        // performed afterwards so a provider outage cannot leave active DB rows
        // whose image URLs have already been destroyed.
        foreach (var storageKey in storageKeys)
        {
            try
            {
                await imageStorage.DeleteAsync(storageKey, CancellationToken.None);
            }
            catch (Exception exception)
            {
                logger.LogError(
                    exception,
                    "Product {ProductId} was soft-deleted, but a product image asset could not be removed. StorageKey: {StorageKey}",
                    request.Id,
                    storageKey);
            }
        }

        return Result.Success();
    }
}
