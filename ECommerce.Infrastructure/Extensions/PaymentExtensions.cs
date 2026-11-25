using ECommerce.Infrastructure.Payments;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Stripe;

namespace ECommerce.Infrastructure.Extensions;

public static class PaymentExtensions
{
    public static IServiceCollection AddPayments(this IServiceCollection services)
    {
        services.AddOptions<StripeSettings>()
            .BindConfiguration(StripeSettings.SectionName)
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<StripeSettings>, StripeSettingsValidator>();

        services.AddSingleton<IStripeClient>(sp =>
        {
            var settings = sp
                .GetRequiredService<IOptions<StripeSettings>>()
                .Value;

            return new StripeClient(settings.SecretKey);
        });

        services.AddScoped<IPaymentGateway, StripePaymentGateway>();
        services.AddScoped<IPaymentWebhookParser, StripePaymentWebhookParser>();

        return services;
    }
}