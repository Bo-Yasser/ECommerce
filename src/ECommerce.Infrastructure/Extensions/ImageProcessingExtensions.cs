using ECommerce.Infrastructure.ImageProcessing;
using ECommerce.UseCases.Common.Images;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Infrastructure.Extensions;
public static class ImageProcessingExtensions
{
    public static IServiceCollection AddImageProcessing(this IServiceCollection services)
    {
        services.AddSingleton<IImageProcessor, SkiaImageProcessor>();

        return services;
    }
}