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

namespace ECommerce.UseCases.Features.Products.Commands.ReplaceMainPicture;

public sealed class ReplaceMainPictureCommandHandler(
    IRepository<Product> productsRepository,
    IImageProcessor imageProcessor,
    IImageStorage imageStorage,
    IUnitOfWork unitOfWork,
    ILogger<ReplaceMainPictureCommandHandler> logger)
    : IRequestHandler<
        ReplaceMainPictureCommand,
        Result<ReplaceMainPictureResponse>>
{
    public async Task<Result<ReplaceMainPictureResponse>> Handle(
        ReplaceMainPictureCommand request,
        CancellationToken cancellationToken)
    {
        var product = await productsRepository.FirstOrDefaultAsync(
            new ProductByIdSpecification(request.ProductId),
            cancellationToken);

        if (product is null)
            return Result<ReplaceMainPictureResponse>.Failure(ProductErrors.NotFound);

        if (!product.RowVersion.SequenceEqual(request.RowVersion))
            return Result<ReplaceMainPictureResponse>.Failure(ProductErrors.ConcurrencyConflict);

        var oldStorageKey = product.MainPictureStorageKey;

        var processingResult = await imageProcessor.ProcessAsync(
            request.Content,
            cancellationToken);

        if (processingResult.IsFailure)
            return Result<ReplaceMainPictureResponse>.Failure(processingResult.Error!);

        using var processedImage = processingResult.Value!;

        var storedImage = await imageStorage.UploadProductImageAsync(
            product.Id,
            processedImage.Content,
            cancellationToken);

        var replaceResult = product.ReplaceMainPicture(
            storedImage.Url,
            storedImage.StorageKey);

        if (replaceResult.IsFailure)
        {
            await TryDeleteUploadedAssetAsync(storedImage.StorageKey);
            return Result<ReplaceMainPictureResponse>.Failure(replaceResult.Error!);
        }

        try
        {
            await unitOfWork.BeginTransactionAsync(cancellationToken);
            await unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            await TryDeleteUploadedAssetAsync(storedImage.StorageKey);
            return Result<ReplaceMainPictureResponse>.Failure(ProductErrors.ConcurrencyConflict);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            await TryDeleteUploadedAssetAsync(storedImage.StorageKey);

            throw;
        }

        if (!string.Equals(
            oldStorageKey,
            storedImage.StorageKey,
            StringComparison.Ordinal))
        {
            try
            {
                await imageStorage.DeleteAsync(
                    oldStorageKey,
                    CancellationToken.None);
            }
            catch (Exception exception)
            {
                logger.LogError(
                    exception,
                    "Main picture was replaced in the database, but the previous Cloudinary asset could not be deleted. StorageKey: {StorageKey}",
                    oldStorageKey);
            }
        }

        return Result<ReplaceMainPictureResponse>.Success(
            new ReplaceMainPictureResponse(
                product.MainPictureUrl,
                product.RowVersion));
    }

    private async Task TryDeleteUploadedAssetAsync(string storageKey)
    {
        try
        {
            await imageStorage.DeleteAsync(
                storageKey,
                CancellationToken.None);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Could not compensate Cloudinary image upload. StorageKey: {StorageKey}",
                storageKey);
        }
    }
}