using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.UseCases.Common.Images;
using Microsoft.Extensions.Logging;
using SkiaSharp;
using System.Buffers;

namespace ECommerce.Infrastructure.ImageProcessing;

public sealed class SkiaImageProcessor(
    ILogger<SkiaImageProcessor> logger) : IImageProcessor
{
    private static readonly SemaphoreSlim ProcessingGate = new(
        ImageUploadLimits.MaxConcurrentDecodes,
        ImageUploadLimits.MaxConcurrentDecodes);

    public async Task<Result<ProcessedImage>> ProcessAsync(
        Stream source,
        CancellationToken cancellationToken = default)
    {
        if (source is null || !source.CanRead)
            return Result<ProcessedImage>.Failure(ProductErrors.ImageFileInvalid);

        await ProcessingGate.WaitAsync(cancellationToken);
        try
        {
            var readResult = await ReadBoundedAsync(
                source,
                cancellationToken);

            if (readResult.TooLarge)
                return Result<ProcessedImage>.Failure(ProductErrors.ImageFileTooLarge);

            if (readResult.Content is null ||
                readResult.Content.Length == 0)
            {
                return Result<ProcessedImage>.Failure(ProductErrors.ImageFileRequired);
            }

            return ProcessImage(readResult.Content);
        }
        finally
        {
            ProcessingGate.Release();
        }
    }

    private static async Task<BoundedReadResult> ReadBoundedAsync(Stream source, CancellationToken cancellationToken)
    {
        const int bufferSize = 64 * 1024;

        var rentedBuffer = ArrayPool<byte>.Shared.Rent(bufferSize);

        try
        {
            using var output = new MemoryStream();

            while (true)
            {
                var bytesRead = await source.ReadAsync(
                    rentedBuffer.AsMemory(0, bufferSize),
                    cancellationToken);

                if (bytesRead == 0)
                    break;

                if (output.Length + bytesRead > ImageUploadLimits.MaxFileSizeBytes)
                {
                    return new BoundedReadResult(
                        Content: null,
                        TooLarge: true);
                }

                await output.WriteAsync(
                    rentedBuffer.AsMemory(0, bytesRead),
                    cancellationToken);
            }

            return new BoundedReadResult(
                Content: output.ToArray(),
                TooLarge: false);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(
                rentedBuffer,
                clearArray: true);
        }
    }
    private Result<ProcessedImage> ProcessImage(byte[] encodedBytes)
    {
        using var encodedData = SKData.CreateCopy(encodedBytes);

        // First codec: inspect the image metadata.
        using var inspectionCodec = SKCodec.Create(encodedData);

        if (inspectionCodec is null)
            return Result<ProcessedImage>.Failure(ProductErrors.ImageFileInvalid);

        if (!IsSupportedFormat(inspectionCodec.EncodedFormat))
            return Result<ProcessedImage>.Failure(ProductErrors.ImageFileFormatNotSupported);

        if (inspectionCodec.FrameCount > 0)
            return Result<ProcessedImage>.Failure(ProductErrors.ImageAnimationNotSupported);

        var sourceWidth = inspectionCodec.Info.Width;
        var sourceHeight = inspectionCodec.Info.Height;

        if (sourceWidth <= 0 || sourceHeight <= 0)
            return Result<ProcessedImage>.Failure(ProductErrors.ImageFileInvalid);

        var pixelCount = (long)sourceWidth * sourceHeight;

        if (sourceWidth > ImageUploadLimits.MaxWidth ||
            sourceHeight > ImageUploadLimits.MaxHeight ||
            pixelCount > ImageUploadLimits.MaxPixelCount)
        {
            return Result<ProcessedImage>.Failure(ProductErrors.ImageDimensionsExceeded);
        }

        // Keep EXIF orientation before disposing the inspection codec.
        var origin = inspectionCodec.EncodedOrigin;

        // Second codec: decode from the beginning of the same encoded data.
        using var decodingCodec = SKCodec.Create(encodedData);

        if (decodingCodec is null)
            return Result<ProcessedImage>.Failure(ProductErrors.ImageFileInvalid);

        using var srgbColorSpace = SKColorSpace.CreateSrgb();

        var sourceInfo = new SKImageInfo(
            sourceWidth,
            sourceHeight,
            SKColorType.Rgba8888,
            SKAlphaType.Premul,
            srgbColorSpace);

        using var sourceBitmap = new SKBitmap(sourceInfo);

        if (sourceBitmap.GetPixels() == IntPtr.Zero)
            return Result<ProcessedImage>.Failure(ProductErrors.ImageProcessingFailed);

        var decodeResult = decodingCodec.GetPixels(
            sourceBitmap.Info,
            sourceBitmap.GetPixels(),
            sourceBitmap.RowBytes,
            SKCodecOptions.Default);

        if (decodeResult != SKCodecResult.Success)
        {
            if (decodeResult is
                SKCodecResult.ErrorInInput or
                SKCodecResult.IncompleteInput or
                SKCodecResult.InvalidInput)
            {
                return Result<ProcessedImage>.Failure(ProductErrors.ImageFileInvalid);
            }

            logger.LogError(
                "SkiaSharp image decoding failed with result: {DecodeResult}.",
                decodeResult);

            return Result<ProcessedImage>.Failure(ProductErrors.ImageProcessingFailed);
        }

        var swapsDimensions = origin is
            SKEncodedOrigin.LeftTop or
            SKEncodedOrigin.RightTop or
            SKEncodedOrigin.RightBottom or
            SKEncodedOrigin.LeftBottom;

        var orientedWidth = swapsDimensions
            ? sourceHeight
            : sourceWidth;

        var orientedHeight = swapsDimensions
            ? sourceWidth
            : sourceHeight;

        var longestSide = Math.Max(
            orientedWidth,
            orientedHeight);

        var scale = Math.Min(
            1d,
            ImageUploadLimits.MaxOutputDimension /
            (double)longestSide);

        var outputWidth = Math.Max(
            1,
            (int)Math.Floor(orientedWidth * scale));

        var outputHeight = Math.Max(
            1,
            (int)Math.Floor(orientedHeight * scale));

        var scaleX = outputWidth / (float)orientedWidth;
        var scaleY = outputHeight / (float)orientedHeight;

        var transform = CreateOrientationMatrix(
            origin,
            sourceWidth,
            sourceHeight,
            scaleX,
            scaleY);

        var outputInfo = new SKImageInfo(
            outputWidth,
            outputHeight,
            SKColorType.Rgba8888,
            SKAlphaType.Premul,
            srgbColorSpace);

        using var outputBitmap = new SKBitmap(outputInfo);

        if (outputBitmap.GetPixels() == IntPtr.Zero)
            return Result<ProcessedImage>.Failure(ProductErrors.ImageProcessingFailed);

        using (var canvas = new SKCanvas(outputBitmap))
        {
            canvas.Clear(SKColors.Transparent);

            canvas.SetMatrix(transform);

            var sampling = new SKSamplingOptions(
                SKFilterMode.Linear,
                SKMipmapMode.None);

            canvas.DrawBitmap(
                sourceBitmap,
                new SKPoint(0, 0),
                sampling,
                null);

            canvas.Flush();
        }

        var outputStream = new MemoryStream();

        var encodedSuccessfully = outputBitmap.Encode(
            outputStream,
            SKEncodedImageFormat.Webp,
            ImageUploadLimits.WebpQuality);

        if (!encodedSuccessfully || outputStream.Length == 0)
        {
            outputStream.Dispose();
            return Result<ProcessedImage>.Failure(ProductErrors.ImageProcessingFailed);
        }

        outputStream.Position = 0;

        return Result<ProcessedImage>.Success(new ProcessedImage(outputStream));
    }
    private static bool IsSupportedFormat(SKEncodedImageFormat format)
    {
        return format is
            SKEncodedImageFormat.Jpeg or
            SKEncodedImageFormat.Png or
            SKEncodedImageFormat.Webp;
    }

    private static SKMatrix CreateOrientationMatrix(
        SKEncodedOrigin origin,
        int sourceWidth,
        int sourceHeight,
        float scaleX,
        float scaleY)
    {
        return origin switch
        {
            SKEncodedOrigin.TopLeft =>
                new SKMatrix(
                    scaleX, 0, 0,
                    0, scaleY, 0,
                    0, 0, 1),

            SKEncodedOrigin.TopRight =>
                new SKMatrix(
                    -scaleX, 0, sourceWidth * scaleX,
                    0, scaleY, 0,
                    0, 0, 1),

            SKEncodedOrigin.BottomRight =>
                new SKMatrix(
                    -scaleX, 0, sourceWidth * scaleX,
                    0, -scaleY, sourceHeight * scaleY,
                    0, 0, 1),

            SKEncodedOrigin.BottomLeft =>
                new SKMatrix(
                    scaleX, 0, 0,
                    0, -scaleY, sourceHeight * scaleY,
                    0, 0, 1),

            SKEncodedOrigin.LeftTop =>
                new SKMatrix(
                    0, scaleX, 0,
                    scaleY, 0, 0,
                    0, 0, 1),

            SKEncodedOrigin.RightTop =>
                new SKMatrix(
                    0, -scaleX, sourceHeight * scaleX,
                    scaleY, 0, 0,
                    0, 0, 1),

            SKEncodedOrigin.RightBottom =>
                new SKMatrix(
                    0, -scaleX, sourceHeight * scaleX,
                    -scaleY, 0, sourceWidth * scaleY,
                    0, 0, 1),

            SKEncodedOrigin.LeftBottom =>
                new SKMatrix(
                    0, scaleX, 0,
                    -scaleY, 0, sourceWidth * scaleY,
                    0, 0, 1),

            _ =>
                SKMatrix.Identity
        };
    }

    private sealed record BoundedReadResult(
        byte[]? Content,
        bool TooLarge);
}