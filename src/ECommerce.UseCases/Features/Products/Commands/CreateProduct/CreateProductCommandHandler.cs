using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.ProductAggregate;
using ECommerce.Domain.Entities.StockAggregate;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Images;
using ECommerce.UseCases.Common.Options;
using ECommerce.UseCases.Common.Utilities;
using ECommerce.UseCases.Features.Products.Specifications;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ECommerce.UseCases.Features.Products.Commands.CreateProduct;

public sealed class CreateProductCommandHandler(
    IRepository<Product> productsRepository,
    IRepository<Stock> stocksRepository,
    IReadRepository<ProductBrand> brandsRepository,
    IReadRepository<ProductType> typesRepository,
    IImageProcessor imageProcessor,
    IImageStorage imageStorage,
    IUnitOfWork unitOfWork,
    ILogger<CreateProductCommandHandler> logger,
    IOptions<CurrencySettings> currencySettings)
    : IRequestHandler<CreateProductCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var brandExists = await brandsRepository.AnyAsync(
            new ProductBrandSpecification(request.ProductBrandId),
            cancellationToken);

        if (!brandExists)
            return Result<Guid>.Failure(ProductErrors.ProductBrandNotFound);

        var typeExists = await typesRepository.AnyAsync(
            new ProductTypeSpecification(request.ProductTypeId),
            cancellationToken);

        if (!typeExists)
            return Result<Guid>.Failure(ProductErrors.ProductTypeNotFound);

        var productSkuExists = await productsRepository.AnyAsync(
            new ProductBySkuSpecificaiton(request.Sku),
            cancellationToken);

        if (productSkuExists)
            return Result<Guid>.Failure(ProductErrors.SkuAlreadyExists);

        var productNameExists = await productsRepository.AnyAsync(
            new ProductByNameSpecification(request.Name),
            cancellationToken);

        if (productNameExists)
            return Result<Guid>.Failure(ProductErrors.NameAlreadyExists);

        var overridesResult = CurrencyPriceOverrideFactory.Create(
            request.PriceOverrides,
            currencySettings.Value);

        if (overridesResult.IsFailure)
            return Result<Guid>.Failure(overridesResult.Error!);

        var productId = Guid.NewGuid();

        var stockResult = Stock.Create(
            Guid.NewGuid(),
            productId,
            0);

        if (stockResult.IsFailure)
            return Result<Guid>.Failure(stockResult.Error!);

        // Decode, validate, normalize, resize, and encode the uploaded image
        var processingResult = await imageProcessor.ProcessAsync(
            request.MainPictureContent,
            cancellationToken);

        if (processingResult.IsFailure)
            return Result<Guid>.Failure(processingResult.Error!);

        using var processedImage = processingResult.Value!;

        var storedImage = await imageStorage.UploadProductImageAsync(
            productId,
            processedImage.Content,
            cancellationToken);

        var productResult = Product.Create(
            productId,
            request.Sku,
            request.Name,
            request.Description,
            storedImage.Url,
            storedImage.StorageKey,
            request.BasePriceUsd,
            request.ProductBrandId,
            request.ProductTypeId,
            overridesResult.Value);

        if (productResult.IsFailure)
        {
            await TryDeleteUploadedAssetAsync(storedImage.StorageKey);
            return Result<Guid>.Failure(productResult.Error!);
        }

        try
        {
            await unitOfWork.BeginTransactionAsync(cancellationToken);

            productsRepository.Add(productResult.Value);
            stocksRepository.Add(stockResult.Value);

            await unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result<Guid>.Success(productId);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            await TryDeleteUploadedAssetAsync(storedImage.StorageKey);

            throw;
        }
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