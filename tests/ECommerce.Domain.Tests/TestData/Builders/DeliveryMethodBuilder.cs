using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.Pricing;

namespace ECommerce.Domain.Tests.TestData.Builders;

public sealed class DeliveryMethodBuilder
{
    private CurrencyPriceOverride[] _priceOverrides = [];

    public DeliveryMethodBuilder WithPriceOverrides(IEnumerable<CurrencyPriceOverride> priceOverrides)
    {
        ArgumentNullException.ThrowIfNull(priceOverrides);

        _priceOverrides = priceOverrides.ToArray();
        return this;
    }

    public DeliveryMethod Build()
    {
        var result = DeliveryMethod.Create(
            Guid.NewGuid(),
            "Delivery Method 1",
            1m,
            "3-5 Days",
            null,
            true,
            0,
            _priceOverrides);

        if (result.IsFailure)
        {
            var error = result.Error!;
            throw new InvalidOperationException($"Failed to create DeliveryMethod test data: {error.Code} - {error.Message}");
        }

        return result.Value;
    }
}
