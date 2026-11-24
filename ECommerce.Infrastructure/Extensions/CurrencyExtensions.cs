using ECommerce.Infrastructure.ExchangeRates;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Extensions;

public static class CurrencyExtensions
{
    public static IServiceCollection AddCurrencyAndExchangeRates(
        this IServiceCollection services)
    {
        services.AddSingleton<IValidateOptions<CurrencySettings>, CurrencySettingsValidator>();
        services.AddOptions<CurrencySettings>()
            .BindConfiguration(CurrencySettings.SectionName)
            .ValidateOnStart();

        services.AddHttpClient<IExchangeRateService, FrankfurterExchangeRateService>(
            client =>
            {
                client.BaseAddress = new Uri("https://api.frankfurter.dev/");
                client.Timeout = TimeSpan.FromSeconds(5);
            });

        return services;
    }
}