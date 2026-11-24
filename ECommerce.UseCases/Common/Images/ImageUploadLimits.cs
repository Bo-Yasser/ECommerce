namespace ECommerce.UseCases.Common.Images;

public static class ImageUploadLimits
{
    // Maximum size of the original uploaded file.
    public const long MaxFileSizeBytes = 5L * 1024 * 1024;

    // Maximum size of the entire multipart HTTP request.
    // The extra space is for boundaries, headers, RowVersion, and form fields.
    public const long MaxRequestBodyBytes = MaxFileSizeBytes + (64L * 1024);

    // Maximum dimensions of the decoded source image.
    public const int MaxWidth = 6000;
    public const int MaxHeight = 6000;

    // Maximum number of decoded pixels.
    public const long MaxPixelCount = 12_000_000;

    // Maximum dimensions of the stored image after processing.
    public const int MaxOutputDimension = 2400;

    // WebP quality: 0-100.
    public const int WebpQuality = 82;

    // Limit concurrent native image decoding operations per API process.
    public const int MaxConcurrentDecodes = 2;
}