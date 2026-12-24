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

        var skuResult = ValidateSku(sku);
        if (skuResult.IsFailure)
            return Result<Product>.Failure(skuResult.Error!);

        var nameResult = ValidateName(name);
        if (nameResult.IsFailure)
            return Result<Product>.Failure(nameResult.Error!);

        var descriptionResult = ValidateDescription(description);
        if (descriptionResult.IsFailure)
            return Result<Product>.Failure(descriptionResult.Error!);

        var pictureResult = ValidateMainPicture(mainPictureUrl, mainPictureStorageKey);
        if (pictureResult.IsFailure)
            return Result<Product>.Failure(pictureResult.Error!);

        var basePriceResult = ValidateBasePrice(basePrice);
        if (basePriceResult.IsFailure)
            return Result<Product>.Failure(basePriceResult.Error!);

        var priceOverridesResult = PreparePriceOverrides(priceOverrides ?? []);
        if (priceOverridesResult.IsFailure)
            return Result<Product>.Failure(priceOverridesResult.Error!);

        var brandResult = ValidateBrand(productBrandId);
        if (brandResult.IsFailure)
            return Result<Product>.Failure(brandResult.Error!);

        var typeResult = ValidateType(productTypeId);
        if (typeResult.IsFailure)
            return Result<Product>.Failure(typeResult.Error!);

        var product = new Product
        {
            Id = id,
            Sku = skuResult.Value,
            Name = nameResult.Value,
            Description = descriptionResult.Value,
            MainPictureUrl = pictureResult.Value.Url,
            MainPictureStorageKey = pictureResult.Value.StorageKey,
            BasePriceUsd = basePriceResult.Value,
            ProductBrandId = brandResult.Value,
            ProductTypeId = typeResult.Value
        };

        product._priceOverrides.AddRange(priceOverridesResult.Value!);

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
        var nameResult = ValidateName(name);
        if (nameResult.IsFailure)
            return Result.Failure(nameResult.Error!);

        var descriptionResult = ValidateDescription(description);
        if (descriptionResult.IsFailure)
            return Result.Failure(descriptionResult.Error!);

        var skuResult = ValidateSku(sku);
        if (skuResult.IsFailure)
            return Result.Failure(skuResult.Error!);

        var basePriceResult = ValidateBasePrice(basePrice);
        if (basePriceResult.IsFailure)
            return Result.Failure(basePriceResult.Error!);

        List<CurrencyPriceOverride>? requestedCopies = null;

        if (priceOverrides is not null)
        {
            var priceOverridesResult = PreparePriceOverrides(priceOverrides);
            if (priceOverridesResult.IsFailure)
                return Result.Failure(priceOverridesResult.Error!);

            requestedCopies = priceOverridesResult.Value!;
        }

        var brandResult = ValidateBrand(productBrandId);
        if (brandResult.IsFailure)
            return Result.Failure(brandResult.Error!);

        var typeResult = ValidateType(productTypeId);
        if (typeResult.IsFailure)
            return Result.Failure(typeResult.Error!);

        Name = nameResult.Value;
        Description = descriptionResult.Value;
        Sku = skuResult.Value;
        BasePriceUsd = basePriceResult.Value;
        ProductBrandId = brandResult.Value;
        ProductTypeId = typeResult.Value;

        if (requestedCopies is not null)
            ApplyPriceOverrides(requestedCopies);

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
        var pictureResult = ValidateMainPicture(
            mainPictureUrl,
            mainPictureStorageKey);

        if (pictureResult.IsFailure)
            return Result.Failure(pictureResult.Error!);

        MainPictureUrl = pictureResult.Value.Url;
        MainPictureStorageKey = pictureResult.Value.StorageKey;

        return Result.Success();
    }

    private static Result<List<CurrencyPriceOverride>> PreparePriceOverrides(IEnumerable<CurrencyPriceOverride> requestedPrices)
    {
        var requested = requestedPrices.ToList();

        var duplicateCurrencyExists = requested
            .GroupBy(
                price => price.CurrencyCode,
                StringComparer.OrdinalIgnoreCase)
            .Any(group => group.Count() > 1);

        if (duplicateCurrencyExists)
            return Result<List<CurrencyPriceOverride>>.Failure(PricingErrors.DuplicateCurrencyPrice);

        // Prepare independent instances before applying any changes
        var requestedCopies = new List<CurrencyPriceOverride>(requested.Count);

        foreach (var requestedPrice in requested)
        {
            var copyResult = CurrencyPriceOverride.Create(
                requestedPrice.CurrencyCode,
                requestedPrice.Amount);

            if (copyResult.IsFailure)
                return Result<List<CurrencyPriceOverride>>.Failure(copyResult.Error!);

            requestedCopies.Add(copyResult.Value!);
        }

        return Result<List<CurrencyPriceOverride>>.Success(requestedCopies);
    }
    private void ApplyPriceOverrides(IReadOnlyList<CurrencyPriceOverride> requestedCopies)
    {
        // Remove omitted overrides and update existing amounts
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

            _ = existing.UpdateAmount(replacement.Amount);
        }

        // Add new overrides
        foreach (var requestedPrice in requestedCopies)
        {
            var alreadyExists = _priceOverrides.Any(existing =>
                existing.CurrencyCode.Equals(
                    requestedPrice.CurrencyCode,
                    StringComparison.OrdinalIgnoreCase));

            if (!alreadyExists)
                _priceOverrides.Add(requestedPrice);
        }
    }
    private static Result<decimal> ValidateBasePrice(decimal price)
    {
        if (price < 0)
            return Result<decimal>.Failure(ProductErrors.NegativePrice);

        if (!MoneyRules.HasValidScale(price))
            return Result<decimal>.Failure(PricingErrors.InvalidAmountScale);

        return Result<decimal>.Success(price);
    }

    private static Result<string> ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result<string>.Failure(ProductErrors.NameRequired);

        name = name.Trim();

        if (name.Length > MaxNameLength)
            return Result<string>.Failure(ProductErrors.NameLengthExceeded);

        return Result<string>.Success(name);
    }

    private static Result<string> ValidateDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            return Result<string>.Failure(ProductErrors.DescriptionRequired);

        description = description.Trim();

        if (description.Length > MaxDescriptionLength)
            return Result<string>.Failure(ProductErrors.DescriptionLengthExceeded);

        return Result<string>.Success(description);
    }

    private static Result<(string Url, string StorageKey)> ValidateMainPicture(string pictureUrl,string storageKey)
    {
        if (string.IsNullOrWhiteSpace(pictureUrl))
            return Result<(string Url, string StorageKey)>.Failure(ProductErrors.MainPictureUrlRequired);

        if (string.IsNullOrWhiteSpace(storageKey))
            return Result<(string Url, string StorageKey)>.Failure(ProductErrors.MainPictureStorageKeyRequired);

        var trimmedPictureUrl = pictureUrl.Trim();
        var trimmedStorageKey = storageKey.Trim();

        if (trimmedPictureUrl.Length > MaxMainPictureUrlLength)
            return Result<(string Url, string StorageKey)>.Failure(ProductErrors.MainPictureUrlLengthExceeded);

        if (trimmedStorageKey.Length > MaxMainPictureStorageKeyLength)
            return Result<(string Url, string StorageKey)>.Failure(ProductErrors.MainPictureStorageKeyLengthExceeded);

        if (!Uri.TryCreate(trimmedPictureUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            return Result<(string Url, string StorageKey)>.Failure(ProductErrors.MainPictureUrlInvalid);
        }

        return Result<(string Url, string StorageKey)>.Success((trimmedPictureUrl, trimmedStorageKey));
    }

    private static Result<Guid> ValidateBrand(Guid productBrandId)
    {
        if (productBrandId == Guid.Empty)
            return Result<Guid>.Failure(ProductErrors.ProductBrandRequired);

        return Result<Guid>.Success(productBrandId);
    }

    private static Result<Guid> ValidateType(Guid productTypeId)
    {
        if (productTypeId == Guid.Empty)
            return Result<Guid>.Failure(ProductErrors.ProductTypeRequired);

        return Result<Guid>.Success(productTypeId);
    }

    private static Result<string> ValidateSku(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            return Result<string>.Failure(ProductErrors.SkuRequired);

        var normalizedSku = sku.Trim().ToUpperInvariant();

        if (normalizedSku.Length > MaxSkuLength)
            return Result<string>.Failure(ProductErrors.SkuLengthExceeded);

        if (!Regex.IsMatch(normalizedSku, "^[A-Z0-9_-]+$"))
            return Result<string>.Failure(ProductErrors.SkuInvalidFormat);

        return Result<string>.Success(normalizedSku);
    }
    private void TouchRelatedData() => UpdatedAt = DateTimeOffset.UtcNow;

}
