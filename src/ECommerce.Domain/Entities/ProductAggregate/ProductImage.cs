using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;

namespace ECommerce.Domain.Entities.ProductAggregate;

public sealed class ProductImage : BaseEntity
{
    public const int MaxUrlLength = 500;
    public const int MaxStorageKeyLength = 255;

    public Guid ProductId { get; private set; }
    public string Url { get; private set; } = null!;
    public string StorageKey { get; private set; } = null!;
    public int DisplayOrder { get; private set; }

    private ProductImage() { }

    internal static Result<ProductImage> Create(
        Guid id,
        string url,
        string storageKey,
        int displayOrder)
    {
        if (id == Guid.Empty)
            return Result<ProductImage>.Failure(ProductErrors.ImageInvalidId);

        var image = new ProductImage { Id = id };

        var urlResult = image.SetUrl(url);
        if (urlResult.IsFailure)
            return Result<ProductImage>.Failure(urlResult.Error!);

        var storageKeyResult = image.SetStorageKey(storageKey);
        if (storageKeyResult.IsFailure)
            return Result<ProductImage>.Failure(storageKeyResult.Error!);

        var displayOrderResult = image.SetDisplayOrder(displayOrder);
        if (displayOrderResult.IsFailure)
            return Result<ProductImage>.Failure(displayOrderResult.Error!);

        return Result<ProductImage>.Success(image);
    }

    internal Result SetDisplayOrder(int displayOrder)
    {
        if (displayOrder < 1)
            return Result.Failure(ProductErrors.ImageDisplayOrderInvalid);

        DisplayOrder = displayOrder;
        return Result.Success();
    }
    internal void SetProductId(Guid productId) => ProductId = productId;

    private Result SetUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return Result.Failure(ProductErrors.ImageUrlRequired);

        var trimmedUrl = url.Trim();

        if (trimmedUrl.Length > MaxUrlLength)
            return Result.Failure(ProductErrors.ImageUrlLengthExceeded);

        if (!Uri.TryCreate(trimmedUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            return Result.Failure(ProductErrors.ImageUrlInvalid);
        }

        Url = trimmedUrl;
        return Result.Success();
    }

    private Result SetStorageKey(string storageKey)
    {
        if (string.IsNullOrWhiteSpace(storageKey))
            return Result.Failure(ProductErrors.ImageStorageKeyRequired);

        var trimmedKey = storageKey.Trim();

        if (trimmedKey.Length > MaxStorageKeyLength)
            return Result.Failure(ProductErrors.ImageStorageKeyLengthExceeded);

        StorageKey = trimmedKey;
        return Result.Success();
    }
}
