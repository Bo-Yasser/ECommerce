using ECommerce.Domain.Repositories;
using ECommerce.Infrastructure.Identity;
using ECommerce.Infrastructure.Interceptors;
using ECommerce.Infrastructure.Persistence.DbContexts;
using ECommerce.Infrastructure.Persistence.Seeding;
using ECommerce.Infrastructure.Repositories;
using ECommerce.Infrastructure.Security;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration config,
        IHostEnvironment environment)
    {
        services.AddScoped<SoftDeleteInterceptor>();
        services.AddScoped<AuditInterceptor>();

        services.AddDbContext<StoreDbContext>((sp, options) =>
        {
            options.UseSqlServer(
                config.GetConnectionString("DefaultConnection"),
                sql => sql.MigrationsHistoryTable("__ApplicationMigrationsHistory"))
                    .AddInterceptors(
                        sp.GetRequiredService<SoftDeleteInterceptor>(),
                        sp.GetRequiredService<AuditInterceptor>()
                    );

            if (environment.IsDevelopment())
            {
                options.EnableSensitiveDataLogging();
            }
        });

        services.AddDbContext<IdentityStoreDbContext>((sp, options) =>
        {
            options.UseSqlServer(
                config.GetConnectionString("DefaultConnection"),
                sql => sql.MigrationsHistoryTable("__IdentityMigrationsHistory"))
                    .AddInterceptors(
                        sp.GetRequiredService<SoftDeleteInterceptor>(),
                        sp.GetRequiredService<AuditInterceptor>()
                    );

            if (environment.IsDevelopment())
            {
                options.EnableSensitiveDataLogging();
            }
        });

        services.AddScoped<IdentitySeeder>();
        services.AddScoped<IDataSeeder, ProductBrandSeeder>();
        services.AddScoped<IDataSeeder, ProductTypeSeeder>();
        services.AddScoped<IDataSeeder, DeliveryMethodSeeder>();
        services.AddScoped<DatabaseSeeder>();

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped(typeof(IReadRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IIdentityUnitOfWork, IdentityUnitOfWork>();

        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        services.AddHybridCacheWithEntitiesCaching(config);
        services.AddAuthAndIdentityConfigurations();
        services.AddEmailConfigurations();


        services.AddSingleton<IOtpGenerator, NumericOtpGenerator>();

        services.AddOptions<OtpProtectionSettings>()
            .BindConfiguration(OtpProtectionSettings.SectionName)
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<OtpProtectionSettings>, OtpProtectionSettingsValidator>();

        services.AddSingleton<IOtpProtector, HmacOtpProtector>();
        services.AddScoped<IBasketResponseBuilder, BasketResponseBuilder>();


        services.AddCurrencyAndExchangeRates();
        services.AddPayments();
        services.AddStorage();
        services.AddImageProcessing();

        return services;

    }
}
