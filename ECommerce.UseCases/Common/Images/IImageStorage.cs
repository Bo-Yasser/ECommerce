namespace ECommerce.UseCases.Common.Images;

public interface IImageStorage
{
    Task<StoredImage> UploadProductImageAsync(
        Guid productId,
        Stream content,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        string storageKey,
        CancellationToken cancellationToken = default);
}