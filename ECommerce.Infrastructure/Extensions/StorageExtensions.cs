using CloudinaryDotNet;
using ECommerce.Infrastructure.Storage;
using ECommerce.UseCases.Common.Images;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Extensions;

public static class StorageExtensions
{
    public static IServiceCollection AddStorage(this IServiceCollection services)
    {
        services.AddOptions<CloudinarySettings>()
            .BindConfiguration(CloudinarySettings.SectionName)
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<CloudinarySettings>, CloudinarySettingsValidator>();

        services.AddSingleton<Cloudinary>(serviceProvider =>
        {
            var settings = serviceProvider
                .GetRequiredService<IOptions<CloudinarySettings>>()
                .Value;

            var account = new Account(
                settings.CloudName,
                settings.ApiKey,
                settings.ApiSecret);

            var cloudinary = new Cloudinary(account);
            cloudinary.Api.Secure = true;
            return cloudinary;
        });

        services.AddScoped<IImageStorage, CloudinaryImageStorage>();

        return services;
    }
}
