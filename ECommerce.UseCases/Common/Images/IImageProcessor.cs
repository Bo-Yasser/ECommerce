using ECommerce.Domain.Common;

namespace ECommerce.UseCases.Common.Images;

public interface IImageProcessor
{
    Task<Result<ProcessedImage>> ProcessAsync(
        Stream source,
        CancellationToken cancellationToken = default);
}