using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using ECommerce.UseCases.Common.Images;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Storage;

public sealed class CloudinaryImageStorage(
    Cloudinary cloudinary,
    IOptions<CloudinarySettings> options) : IImageStorage
{
    private readonly CloudinarySettings _settings = options.Value;

    public async Task<StoredImage> UploadProductImageAsync(
        Guid productId,
        Stream content,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);

        if (!content.CanRead)
            throw new ArgumentException(
                "Image content stream must be readable.",
                nameof(content));

        if (content.CanSeek)
            content.Position = 0;

        var publicId = $"{_settings.PublicIdPrefix.Trim('/')}/{productId:N}/{Guid.NewGuid():N}";

        var uploadParams = new ImageUploadParams
        {
            File = new FileDescription("product-image.webp", content),
            PublicId = publicId,
            Overwrite = false,
            UseFilename = false,
            UniqueFilename = false
        };

        var uploadResult = await cloudinary.UploadAsync(
            uploadParams,
            cancellationToken);

        if (uploadResult.Error is not null)
            throw new InvalidOperationException( $"Cloudinary upload failed: {uploadResult.Error.Message}");

        if (uploadResult.SecureUrl is null || string.IsNullOrWhiteSpace(uploadResult.PublicId))
            throw new InvalidOperationException("Cloudinary returned an incomplete upload response.");

        return new StoredImage(
            uploadResult.SecureUrl.AbsoluteUri,
            uploadResult.PublicId);
    }

    public async Task DeleteAsync(
        string storageKey,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(storageKey))
            return;

        cancellationToken.ThrowIfCancellationRequested();

        var deletionParams = new DeletionParams(storageKey)
        {
            ResourceType = ResourceType.Image,
            Invalidate = true
        };

        var deletionResult = await cloudinary.DestroyAsync(deletionParams);

        if (deletionResult.Error is not null)
            throw new InvalidOperationException($"Cloudinary deletion failed: {deletionResult.Error.Message}");
    }
}