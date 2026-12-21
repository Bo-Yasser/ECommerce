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

namespace ECommerce.UseCases.Features.Products.Commands.AddProductImage;

public sealed class AddProductImageCommandHandler(
    IRepository<Product> productsRepository,
    IImageProcessor imageProcessor,
    IImageStorage imageStorage,
    IUnitOfWork unitOfWork,
    ILogger<AddProductImageCommandHandler> logger)
    : IRequestHandler<AddProductImageCommand, Result<AddProductImageResponse>>
{
    public async Task<Result<AddProductImageResponse>> Handle(
        AddProductImageCommand request,
        CancellationToken cancellationToken)
    {
        var product = await productsRepository.FirstOrDefaultAsync(
            new ProductWithImagesByIdSpecification(request.ProductId),
            cancellationToken);

        if (product is null)
            return Result<AddProductImageResponse>.Failure(ProductErrors.NotFound);

        if (!product.RowVersion.SequenceEqual(request.RowVersion))
            return Result<AddProductImageResponse>.Failure(ProductErrors.ConcurrencyConflict);

        if (product.Images.Count >= Product.MaxGalleryImages)
            return Result<AddProductImageResponse>.Failure(ProductErrors.ImageLimitReached);

        if (request.DisplayOrder > product.Images.Count + 1)
            return Result<AddProductImageResponse>.Failure(ProductErrors.ImageDisplayOrderOutOfRange);

        var processingResult = await imageProcessor.ProcessAsync(
            request.Content,
            cancellationToken);

        if (processingResult.IsFailure)
            return Result<AddProductImageResponse>.Failure(processingResult.Error!);

        using var processedImage = processingResult.Value!;

        var storedImage = await imageStorage.UploadProductImageAsync(
            product.Id,
            processedImage.Content,
            cancellationToken);

        var addResult = product.AddImage(
            Guid.NewGuid(),
            storedImage.Url,
            storedImage.StorageKey,
            request.DisplayOrder);

        if (addResult.IsFailure)
        {
            await TryDeleteUploadedAssetAsync(storedImage.StorageKey);
            return Result<AddProductImageResponse>.Failure(addResult.Error!);
        }

        try
        {
            await unitOfWork.BeginTransactionAsync(cancellationToken);
            await unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            await TryDeleteUploadedAssetAsync(storedImage.StorageKey);
            return Result<AddProductImageResponse>.Failure(ProductErrors.ConcurrencyConflict);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            await TryDeleteUploadedAssetAsync(storedImage.StorageKey);

            throw;
        }

        var image = addResult.Value;

        return Result<AddProductImageResponse>.Success(
            new AddProductImageResponse(
                new ProductImageResponse(
                    image.Id,
                    image.Url,
                    image.DisplayOrder),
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