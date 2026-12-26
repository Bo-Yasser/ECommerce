using ECommerce.Domain.Entities.Pricing;
using ECommerce.Domain.Entities.ProductAggregate;

namespace ECommerce.Domain.Tests.TestData.Builders;

public sealed class ProductBuilder
{
    private CurrencyPriceOverride[] _priceOverrides = [];
    private ProductImageData[] _images = [];

    public ProductBuilder WithPriceOverrides(IEnumerable<CurrencyPriceOverride> priceOverrides)
    {
        ArgumentNullException.ThrowIfNull(priceOverrides);

        _priceOverrides = priceOverrides.ToArray();
        return this;
    }

    public ProductBuilder WithImages(IEnumerable<ProductImageData> images)
    {
        ArgumentNullException.ThrowIfNull(images);

        _images = images.ToArray();
        return this;
    }

    public Product Build()
    {
        var result = Product.Create(
            Guid.NewGuid(),
            "AAA-12-BC",
            "Shoes",
            "Best Shoes",
            "https://www.pic.com",
            "KEY",
            1m,
            Guid.NewGuid(),
            Guid.NewGuid(),
            _priceOverrides);

        if (result.IsFailure)
        {
            var error = result.Error!;
            throw new InvalidOperationException($"Failed to create Product test data: {error.Code} - {error.Message}");
        }

        var product = result.Value!;

        foreach (var image in _images.OrderBy(image => image.DisplayOrder))
        {
            var imageResult = product.AddImage(
                image.Id,
                image.Url,
                image.StorageKey,
                image.DisplayOrder);

            if (imageResult.IsFailure)
            {
                var error = imageResult.Error!;
                throw new InvalidOperationException($"Failed to add Product image to test data: {error.Code} - {error.Message}");
            }
        }

        return product;
    }
}