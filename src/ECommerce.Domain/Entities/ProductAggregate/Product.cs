using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.Pricing;
using ECommerce.Domain.Entities.StockAggregate;
using System.Text.RegularExpressions;

namespace ECommerce.Domain.Entities.ProductAggregate;

public sealed class Product : BaseEntity
{
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public string Sku { get; private set; } = null!;
    public string MainPictureUrl { get; private set; } = null!;
    public string MainPictureStorageKey { get; private set; } = null!;
    public decimal BasePriceUsd { get; private set; }

    private readonly List<CurrencyPriceOverride> _priceOverrides = [];
    public IReadOnlyList<CurrencyPriceOverride> PriceOverrides
        => _priceOverrides.AsReadOnly();
    public byte[] RowVersion { get; private set; } = [];

    // ProductBrand One Brand include Many Products 1:M
    public Guid ProductBrandId { get; private set; }
    public ProductBrand ProductBrand { get; private set; } = null!;

    // ProductType One Type include Many Products 1:M
    public Guid ProductTypeId { get; private set; }
    public ProductType ProductType { get; private set; } = null!;
    public Stock Stock { get; private set; } = null!;

    private readonly List<ProductImage> _images = [];
    public IReadOnlyList<ProductImage> Images => _images.AsReadOnly();


    public const int MaxNameLength = 200;
    public const int MaxDescriptionLength = 1000;
    public const int MaxSkuLength = 50;
    public const int MaxMainPictureUrlLength = 500;
    public const int MaxMainPictureStorageKeyLength = 255;
    public const int MaxGalleryImages = 10;
    private Product() { } // important for EF Core

    public static Result<Product> Create(
        Guid id,
        string sku,
        string name,
        string description,
        string mainPictureUrl,
        string mainPictureStorageKey,
        decimal basePrice,
        Guid productBrandId,
        Guid productTypeId,
        IEnumerable<CurrencyPriceOverride>? priceOverrides = null)
    {
        if (id == Guid.Empty)
            return Result<Product>.Failure(ProductErrors.InvalidId);
        var product = new Product() { Id = id };

        var skuResult = product.SetSku(sku);
        if (skuResult.IsFailure)
            return Result<Product>.Failure(skuResult.Error!);

        var nameResult = product.SetName(name);
        if (nameResult.IsFailure)
            return Result<Product>.Failure(nameResult.Error!);

        var descriptionResult = product.SetDescription(description);
        if (descriptionResult.IsFailure)
            return Result<Product>.Failure(descriptionResult.Error!);

        var pictureUrlResult = product.SetMainPicture(mainPictureUrl, mainPictureStorageKey);
        if (pictureUrlResult.IsFailure)
            return Result<Product>.Failure(pictureUrlResult.Error!);

        var basePriceResult = product.SetBasePrice(basePrice);
        if (basePriceResult.IsFailure)
            return Result<Product>.Failure(basePriceResult.Error!);

        var priceOverridesResult = product.InitializePriceOverrides(priceOverrides);
        if (priceOverridesResult.IsFailure)
            return Result<Product>.Failure(priceOverridesResult.Error!);

        var brandResult = product.SetBrand(productBrandId);
        if (brandResult.IsFailure)
            return Result<Product>.Failure(brandResult.Error!);

        var typeResult = product.SetType(productTypeId);
        if (typeResult.IsFailure)
            return Result<Product>.Failure(typeResult.Error!);


        return Result<Product>.Success(product);

    }
    public Result Update(
        string sku,
        string name,
        string description,
        decimal basePrice,
        Guid productBrandId,
        Guid productTypeId,
        IEnumerable<CurrencyPriceOverride>? priceOverrides = null)
    {
        var nameResult = SetName(name);
        if (nameResult.IsFailure)
            return nameResult;

        var descriptionResult = SetDescription(description);
        if (descriptionResult.IsFailure)
            return descriptionResult;

        var skuResult = SetSku(sku);
        if (skuResult.IsFailure)
            return skuResult;

        var basePriceResult = SetBasePrice(basePrice);
        if (basePriceResult.IsFailure)
            return basePriceResult;

        var priceOverridesResult = UpdatePriceOverrides(priceOverrides);
        if (priceOverridesResult.IsFailure)
            return priceOverridesResult;

        var brandResult = SetBrand(productBrandId);
        if (brandResult.IsFailure)
            return brandResult;

        var typeResult = SetType(productTypeId);
        if (typeResult.IsFailure)
            return typeResult;

        TouchRelatedData();

        return Result.Success();
    }
    public decimal? GetExplicitPrice(string currencyCode)
    {
        var normalized = currencyCode.Trim().ToLowerInvariant();

        return _priceOverrides
            .FirstOrDefault(price => price.CurrencyCode == normalized)?.Amount;
    }

    public Result<ProductImage> AddImage(
        Guid imageId,
        string url,
        string storageKey,
        int displayOrder)
    {
        if (displayOrder < 1)
            return Result<ProductImage>.Failure(ProductErrors.ImageDisplayOrderInvalid);

        if (_images.Count >= MaxGalleryImages)
            return Result<ProductImage>.Failure(ProductErrors.ImageLimitReached);

        if (displayOrder > _images.Count + 1)
            return Result<ProductImage>.Failure(ProductErrors.ImageDisplayOrderOutOfRange);

        var imageResult = ProductImage.Create(
            imageId,
            url,
            storageKey,
            displayOrder);

        if (imageResult.IsFailure)
            return imageResult;

        var image = imageResult.Value!;

        if (_images.Any(existing =>
            existing.Id == image.Id ||
            existing.StorageKey == image.StorageKey ||
            existing.Url == image.Url))
        {
            return Result<ProductImage>.Failure(ProductErrors.ImageAlreadyExists);
        }

        var imagesToShift = _images
            .Where(existing => existing.DisplayOrder >= displayOrder)
            .ToList();

        foreach (var existingImage in imagesToShift)
        {
            existingImage.SetDisplayOrder(existingImage.DisplayOrder + 1);
        }

        image.SetProductId(Id);
        _images.Add(image);

        TouchRelatedData();
        return Result<ProductImage>.Success(image);
    }

    public Result RemoveImage(Guid imageId)
    {
        var image = _images.FirstOrDefault(i => i.Id == imageId);

        if (image is null)
            return Result.Failure(ProductErrors.ImageNotFound);

        var removedDisplayOrder = image.DisplayOrder;

        _images.Remove(image);

        foreach (var followingImage in _images.Where(i => i.DisplayOrder > removedDisplayOrder))
        {
            followingImage.SetDisplayOrder(followingImage.DisplayOrder - 1);
        }

        TouchRelatedData();
        return Result.Success();
    }

    public Result ReplaceMainPicture(
        string mainPictureUrl,
        string mainPictureStorageKey)
    {
        var pictureResult = SetMainPicture(
            mainPictureUrl,
            mainPictureStorageKey);

        if (pictureResult.IsFailure)
            return pictureResult;

        return Result.Success();
    }

    private Result InitializePriceOverrides(IEnumerable<CurrencyPriceOverride>? requestedPrices)
    {
        if (requestedPrices is null)
            return Result.Success();

        var requested = requestedPrices.ToList();

        var duplicateCurrencyExists = requested
            .GroupBy(price => price.CurrencyCode,
                StringComparer.OrdinalIgnoreCase)
            .Any(group => group.Count() > 1);

        if (duplicateCurrencyExists)
            return Result.Failure(PricingErrors.DuplicateCurrencyPrice);


        foreach (var requestedPrice in requested)
        {
            var currencyOverrideResult = CurrencyPriceOverride.Create(
                requestedPrice.CurrencyCode,
                requestedPrice.Amount);

            if (currencyOverrideResult.IsFailure)
                return Result.Failure(currencyOverrideResult.Error!);

            _priceOverrides.Add(currencyOverrideResult.Value);
        }
        return Result.Success();

    }
    private Result UpdatePriceOverrides(IEnumerable<CurrencyPriceOverride>? requestedPrices)
    {
        if (requestedPrices is null)
            return Result.Success();

        var requested = requestedPrices.ToList();

        var duplicateCurrencyExists = requested
            .GroupBy(price => price.CurrencyCode,
                StringComparer.OrdinalIgnoreCase)
            .Any(group => group.Count() > 1);

        if (duplicateCurrencyExists)
            return Result.Failure(PricingErrors.DuplicateCurrencyPrice);

        // Prepare independent instances before modifying the current collection
        var requestedCopies = new List<CurrencyPriceOverride>(requested.Count);

        foreach (var requestedPrice in requested)
        {
            var copyResult = CurrencyPriceOverride.Create(
                requestedPrice.CurrencyCode,
                requestedPrice.Amount);

            if (copyResult.IsFailure)
                return Result.Failure(copyResult.Error!);

            requestedCopies.Add(copyResult.Value!);
        }

        // Remove Omitted Overrides, Update Existing Overrides Amount
        foreach (var existing in _priceOverrides.ToList())
        {
            var replacement = requestedCopies.FirstOrDefault(price =>
                price.CurrencyCode.Equals(
                    existing.CurrencyCode,
                    StringComparison.OrdinalIgnoreCase));

            if (replacement is null)
            {
                _priceOverrides.Remove(existing);
                continue;
            }

            var updateResult = existing.UpdateAmount(replacement.Amount);

            if (updateResult.IsFailure)
                return Result.Failure(updateResult.Error!);
        }

        // Add New Overrides
        foreach (var requestedPrice in requestedCopies)
        {
            var alreadyExists = _priceOverrides.Any(existing =>
                existing.CurrencyCode.Equals(
                    requestedPrice.CurrencyCode,
                    StringComparison.OrdinalIgnoreCase));

            if (!alreadyExists)
                _priceOverrides.Add(requestedPrice);
        }

        return Result.Success();
    }
    private Result SetBasePrice(decimal price)
    {
        if (price < 0) 
            return Result.Failure(ProductErrors.NegativePrice);

        BasePriceUsd = price;
        return Result.Success();
    }
    private Result SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) 
            return Result.Failure(ProductErrors.NameRequired);

        name = name.Trim();
        if (name.Length > MaxNameLength) 
            return Result.Failure(ProductErrors.NameLengthExceeded);

        Name = name;
        return Result.Success();
    }
    private Result SetDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description)) 
            return Result.Failure(ProductErrors.DescriptionRequired);

        description = description.Trim();
        if (description.Length > MaxDescriptionLength) 
            return Result.Failure(ProductErrors.DescriptionLengthExceeded);
        
        Description = description;
        return Result.Success();
    }
    private Result SetMainPicture(string pictureUrl, string storageKey)
    {
        if (string.IsNullOrWhiteSpace(pictureUrl)) 
            return Result.Failure(ProductErrors.MainPictureUrlRequired);

        if (string.IsNullOrWhiteSpace(storageKey))
            return Result.Failure(ProductErrors.MainPictureStorageKeyRequired);

        var trimmedPictureUrl = pictureUrl.Trim();
        var trimmedStorageKey = storageKey.Trim();


        if (trimmedPictureUrl.Length > MaxMainPictureUrlLength) 
            return Result.Failure(ProductErrors.MainPictureUrlLengthExceeded);

        if (trimmedStorageKey.Length > MaxMainPictureStorageKeyLength)
            return Result.Failure(ProductErrors.MainPictureStorageKeyLengthExceeded);

        if (!Uri.TryCreate(trimmedPictureUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            return Result.Failure(ProductErrors.MainPictureUrlInvalid);
        }

        MainPictureUrl = trimmedPictureUrl;
        MainPictureStorageKey = trimmedStorageKey;
        return Result.Success();
    }
    private Result SetBrand(Guid productBrandId)
    {
        if (productBrandId == Guid.Empty) 
            return Result.Failure(ProductErrors.ProductBrandRequired);

        ProductBrandId = productBrandId;
        return Result.Success();
    }
    private Result SetType(Guid productTypeId)
    {
        if (productTypeId == Guid.Empty) 
            return Result.Failure(ProductErrors.ProductTypeRequired);

        ProductTypeId = productTypeId;
        return Result.Success();
    }

    private Result SetSku(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            return Result.Failure(ProductErrors.SkuRequired);

        var normalizedSku = sku.Trim().ToUpperInvariant();

        if (normalizedSku.Length > MaxSkuLength)
            return Result.Failure(ProductErrors.SkuLengthExceeded);

        if (!Regex.IsMatch(normalizedSku, "^[A-Z0-9_-]+$"))
            return Result.Failure(ProductErrors.SkuInvalidFormat);

        Sku = normalizedSku;
        return Result.Success();
    }

    private void TouchRelatedData() => UpdatedAt = DateTimeOffset.UtcNow;

}
