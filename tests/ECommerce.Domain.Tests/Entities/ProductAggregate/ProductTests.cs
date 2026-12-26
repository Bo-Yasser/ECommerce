using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.Pricing;
using ECommerce.Domain.Entities.ProductAggregate;
using ECommerce.Domain.Tests.TestData.Builders;

namespace ECommerce.Domain.Tests.Entities.ProductAggregate;

public sealed class ProductTests
{
    private const string TestPictureUrl = "https://www.picture.com";

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Update_WithNullOrEmptyOrWhitespaceSku_ReturnsSkuRequiredFailure(string? sku)
    {
        // Arrange
        var product = new ProductBuilder().Build();

        // Act
        var result = product.UpdateProduct(sku: sku!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.SkuRequired, result.Error);
    }

    [Fact]
    public void Update_WithSkuExceedingMaxLength_ReturnsSkuLengthExceededFailure()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        var sku = new string('A', Product.MaxSkuLength + 1);

        // Act
        var result = product.UpdateProduct(sku: sku);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.SkuLengthExceeded, result.Error);
    }

    [Fact]
    public void Update_WithSkuExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        var skuBeforeTrimming = " " + new string('A', Product.MaxSkuLength) + " ";
        var expectedSku = new string('A', Product.MaxSkuLength);

        // Act
        var result = product.UpdateProduct(sku: skuBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedSku, product.Sku);
    }

    [Fact]
    public void Update_WithInvalidSkuFormat_ReturnsSkuInvalidFormatFailure()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        // Act
        var result = product.UpdateProduct(sku: "@AAA@");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.SkuInvalidFormat, result.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Update_WithNullOrEmptyOrWhitespaceName_ReturnsNameRequiredFailure(string? name)
    {
        // Arrange
        var product = new ProductBuilder().Build();

        // Act
        var result = product.UpdateProduct(name: name!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.NameRequired, result.Error);
    }

    [Fact]
    public void Update_WithNameExceedingMaxLength_ReturnsNameLengthExceededFailure()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        var name = new string('A', Product.MaxNameLength + 1);

        // Act
        var result = product.UpdateProduct(name: name);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.NameLengthExceeded, result.Error);
    }

    [Fact]
    public void Update_WithNameExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        var nameBeforeTrimming = " " + new string('A', Product.MaxNameLength) + " ";
        var expectedName = new string('A', Product.MaxNameLength);

        // Act
        var result = product.UpdateProduct(name: nameBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedName, product.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Update_WithNullOrEmptyOrWhitespaceDescription_ReturnsDescriptionRequiredFailure(string? description)
    {
        // Arrange
        var product = new ProductBuilder().Build();

        // Act
        var result = product.UpdateProduct(description: description!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.DescriptionRequired, result.Error);
    }

    [Fact]
    public void Update_WithDescriptionExceedingMaxLength_ReturnsDescriptionLengthExceededFailure()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        var description = new string('A', Product.MaxDescriptionLength + 1);

        // Act
        var result = product.UpdateProduct(description: description);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.DescriptionLengthExceeded, result.Error);
    }

    [Fact]
    public void Update_WithDescriptionExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        var descriptionBeforeTrimming = " " + new string('A', Product.MaxDescriptionLength) + " ";
        var expectedDescription = new string('A', Product.MaxDescriptionLength);

        // Act
        var result = product.UpdateProduct(description: descriptionBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedDescription, product.Description);
    }

    [Fact]
    public void Update_WithNegativeBasePrice_ReturnsNegativePriceFailure()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        // Act
        var result = product.UpdateProduct(basePrice: -1.0m);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.NegativePrice, result.Error);
    }

    [Fact]
    public void Update_WithValidBasePrice_ReturnsSuccess()
    {
        // Arrange
        var product = new ProductBuilder().Build();
        var expectedPrice = 1000.0m;

        // Act
        var result = product.UpdateProduct(basePrice: expectedPrice);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedPrice, product.BasePriceUsd);
    }

    [Fact]
    public void Update_WithBasePriceExceedingSupportedPrecision_ReturnsInvalidAmountScaleFailure()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        // Act
        var result = product.UpdateProduct(basePrice: 10.123m);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(PricingErrors.InvalidAmountScale, result.Error);
    }

    [Fact]
    public void Update_WithInvalidBrandId_ReturnsProductBrandRequiredFailure()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        // Act
        var result = product.UpdateProduct(productBrandId: Guid.Empty);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ProductBrandRequired, result.Error);
    }


    [Fact]
    public void Update_WithInvalidTypeId_ReturnsProductTypeRequiredFailure()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        // Act
        var result = product.UpdateProduct(productTypeId: Guid.Empty);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ProductTypeRequired, result.Error);
    }

    [Fact]
    public void Update_WithValidBrandAndTypeIds_ReturnsSuccessAndUpdatesBothIds()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        var expectedBrandId = Guid.NewGuid();
        var expectedTypeId = Guid.NewGuid();

        // Act
        var result = product.UpdateProduct(
            productBrandId: expectedBrandId,
            productTypeId: expectedTypeId);

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(expectedBrandId, product.ProductBrandId);
        Assert.Equal(expectedTypeId, product.ProductTypeId);
    }

    [Fact]
    public void Update_WithNullCurrencyPriceOverrides_ReturnsSuccess()
    {
        // Arrange
        List<CurrencyPriceOverride> initialCurrencyOverrides =
        [
            CurrencyPriceOverride.Create("usd", 10.0m).Value,
            CurrencyPriceOverride.Create("egp", 10.0m).Value
        ];

        var initialCurrencyOverridesCount = 2;
        
        var product = new ProductBuilder()
            .WithPriceOverrides(initialCurrencyOverrides)
            .Build();

        // Act
        var result = product.UpdateProduct(priceOverrides: null);

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(initialCurrencyOverrides[0].CurrencyCode, product.PriceOverrides[0].CurrencyCode);
        Assert.Equal(initialCurrencyOverrides[0].Amount, product.PriceOverrides[0].Amount);

        Assert.Equal(initialCurrencyOverrides[1].CurrencyCode, product.PriceOverrides[1].CurrencyCode);
        Assert.Equal(initialCurrencyOverrides[1].Amount, product.PriceOverrides[1].Amount);

        Assert.Equal(initialCurrencyOverridesCount, product.PriceOverrides.Count);
    }

    [Fact]
    public void Update_WithEmptyCurrencyPriceOverrides_ReturnsSuccess()
    {
        // Arrange
        List<CurrencyPriceOverride> initialCurrencyOverrides =
        [
            CurrencyPriceOverride.Create("usd", 10.0m).Value,
            CurrencyPriceOverride.Create("egp", 10.0m).Value
        ];

        var product = new ProductBuilder()
            .WithPriceOverrides(initialCurrencyOverrides)
            .Build();

        // Act
        var emptyCurrencyOverrides = Array.Empty<CurrencyPriceOverride>();
        var result = product.UpdateProduct(priceOverrides: emptyCurrencyOverrides);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(product.PriceOverrides);
    }

    [Fact]
    public void Update_WithDuplicatedCurrencyPriceOverrides_ReturnsDuplicateCurrencyPriceFailure()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        List<CurrencyPriceOverride> duplicatedCurrencyOverrides =
        [
            CurrencyPriceOverride.Create("usd", 10.0m).Value,
            CurrencyPriceOverride.Create("usd", 10.0m).Value
        ];

        // Act
        var result = product.UpdateProduct(priceOverrides: duplicatedCurrencyOverrides);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(PricingErrors.DuplicateCurrencyPrice, result.Error);
    }

    [Fact]
    public void Update_WithRequestedCurrencyOverridesOmittingExistingCurrency_ReturnsSuccessAndRemovesOmittedCurrencyOverride()
    {
        // Arrange
        IEnumerable<CurrencyPriceOverride> initialCurrencyOverrides =
        [
            CurrencyPriceOverride.Create("usd", 10m).Value,
            CurrencyPriceOverride.Create("egp", 10m).Value,
        ];

        var product = new ProductBuilder()
            .WithPriceOverrides(initialCurrencyOverrides)
            .Build();


        // Act
        List<CurrencyPriceOverride> requestedCurrencyOverrides = 
            [CurrencyPriceOverride.Create("usd", 10m).Value];

        var result = product.UpdateProduct(priceOverrides:requestedCurrencyOverrides);
        var expectedCurrencyOverridesCount = 1;

        // Assert
        Assert.True(result.IsSuccess);

        var currencyOverrides = product.PriceOverrides;

        Assert.DoesNotContain(
            "egp",
            currencyOverrides.Select(price => price.CurrencyCode));

        Assert.Equal(requestedCurrencyOverrides[0].CurrencyCode, currencyOverrides[0].CurrencyCode);
        Assert.Equal(requestedCurrencyOverrides[0].Amount, currencyOverrides[0].Amount);

        Assert.Equal(expectedCurrencyOverridesCount, currencyOverrides.Count);
    }

    [Fact]
    public void Update_WithReplacementForExistingCurrencies_PreservesExistingInstancesAndUpdatesAmounts()
    {
        // Arrange
        var product = new ProductBuilder()
            .WithPriceOverrides(
            [
                CurrencyPriceOverride.Create("usd", 10.0m).Value,
                CurrencyPriceOverride.Create("egp", 10.0m).Value
            ])
            .Build();

        var existingUsdOverride = product.PriceOverrides
            .Single(price => price.CurrencyCode == "usd");

        var existingEgpOverride = product.PriceOverrides
            .Single(price => price.CurrencyCode == "egp");

        CurrencyPriceOverride[] requestedCurrencyOverrides =
        [
            CurrencyPriceOverride.Create("usd", 10.0m).Value,
            CurrencyPriceOverride.Create("egp", 20.0m).Value
        ];

        // Act
        var result = product.UpdateProduct(
            priceOverrides: requestedCurrencyOverrides);

        // Assert
        Assert.True(result.IsSuccess);

        var updatedUsdOverride = product.PriceOverrides
            .Single(price => price.CurrencyCode == "usd");

        var updatedEgpOverride = product.PriceOverrides
            .Single(price => price.CurrencyCode == "egp");

        Assert.Same(existingUsdOverride, updatedUsdOverride);
        Assert.Same(existingEgpOverride, updatedEgpOverride);

        Assert.Equal(10.0m, updatedUsdOverride.Amount);
        Assert.Equal(20.0m, updatedEgpOverride.Amount);

        Assert.Equal(2, product.PriceOverrides.Count);
    }

    [Fact]
    public void Update_WithSharedCurrencyPriceOverride_ReturnsSuccessAndCreatesIndependentInstances()
    {
        // Arrange
        var firstProduct = new ProductBuilder().Build();
        var secondProduct = new ProductBuilder().Build();

        // Act
        var sharedOverride = CurrencyPriceOverride.Create("usd", 10.0m).Value;

        var firstResult = firstProduct.UpdateProduct(priceOverrides: [sharedOverride]);
        var secondResult = secondProduct.UpdateProduct(priceOverrides: [sharedOverride]);

        // Assert
        Assert.True(firstResult.IsSuccess);
        Assert.True(secondResult.IsSuccess);

        var firstOverride = firstProduct.PriceOverrides[0];
        var secondOverride = secondProduct.PriceOverrides[0];

        Assert.NotSame(sharedOverride, firstOverride);
        Assert.NotSame(sharedOverride, secondOverride);
        Assert.NotSame(firstOverride, secondOverride);

        Assert.Equal(sharedOverride.CurrencyCode, firstOverride.CurrencyCode);
        Assert.Equal(sharedOverride.Amount, firstOverride.Amount);

        Assert.Equal(sharedOverride.CurrencyCode, secondOverride.CurrencyCode);
        Assert.Equal(sharedOverride.Amount, secondOverride.Amount);

    }

    [Fact]
    public void Update_WithValidCurrencyPriceOverrides_ReturnsSuccess()
    {
        // Arrange
        List<CurrencyPriceOverride> initialCurrencyOverrides =
        [
            CurrencyPriceOverride.Create("usd", 10m).Value,
            CurrencyPriceOverride.Create("egp", 10m).Value,
        ];

        var product = new ProductBuilder()
            .WithPriceOverrides(initialCurrencyOverrides)
            .Build();


        // Act
        List<CurrencyPriceOverride> expectedCurrencyOverrides =
        [
            CurrencyPriceOverride.Create("usd", 10m).Value,
            CurrencyPriceOverride.Create("egp", 20m).Value,
            CurrencyPriceOverride.Create("eur", 30m).Value,
            CurrencyPriceOverride.Create("pyg", 40m).Value

        ];

        var result = product.UpdateProduct(priceOverrides: expectedCurrencyOverrides);
        var expectedCurrencyOverridesCount = 4;

        // Assert
        Assert.True(result.IsSuccess);

        var currencyOverrides = product.PriceOverrides;

        Assert.Equal(expectedCurrencyOverrides[0].CurrencyCode, currencyOverrides[0].CurrencyCode);
        Assert.Equal(expectedCurrencyOverrides[0].Amount, currencyOverrides[0].Amount);

        Assert.Equal(expectedCurrencyOverrides[1].CurrencyCode, currencyOverrides[1].CurrencyCode);
        Assert.Equal(expectedCurrencyOverrides[1].Amount, currencyOverrides[1].Amount);

        Assert.Equal(expectedCurrencyOverrides[2].CurrencyCode, currencyOverrides[2].CurrencyCode);
        Assert.Equal(expectedCurrencyOverrides[2].Amount, currencyOverrides[2].Amount);

        Assert.Equal(expectedCurrencyOverrides[3].CurrencyCode, currencyOverrides[3].CurrencyCode);
        Assert.Equal(expectedCurrencyOverrides[3].Amount, currencyOverrides[3].Amount);

        Assert.Equal(expectedCurrencyOverridesCount, currencyOverrides.Count);
    }

    [Fact]
    public void Update_WithValidParameters_ReturnsSuccess()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        var id = product.Id;
        var newBrandId = Guid.NewGuid();
        var newTypeId = Guid.NewGuid();

        var newSku = "BBB";
        var newName = "T-Shirt";
        var newDescription = "Best T-Shirt";
        var newBasePrice = 1000.0m;

        List<CurrencyPriceOverride> newCurrencyOverrides =
        [
            CurrencyPriceOverride.Create("usd", 10m).Value,
            CurrencyPriceOverride.Create("egp", 10m).Value,
        ];

        // Act
        var result = product.Update(
            newSku,
            newName,
            newDescription,
            newBasePrice,
            newBrandId,
            newTypeId,
            newCurrencyOverrides);

        var expectedCurrencyOverridesCount = 2;

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(id, product.Id);
        Assert.Equal(newSku, product.Sku);
        Assert.Equal(newName, product.Name);
        Assert.Equal(newDescription, product.Description);
        Assert.Equal(newBasePrice, product.BasePriceUsd);
        Assert.Equal(newBrandId, product.ProductBrandId);
        Assert.Equal(newTypeId, product.ProductTypeId);

        var currencyOverrides = product.PriceOverrides;

        Assert.Equal(newCurrencyOverrides[0].CurrencyCode, currencyOverrides[0].CurrencyCode);
        Assert.Equal(newCurrencyOverrides[0].Amount, currencyOverrides[0].Amount);

        Assert.Equal(newCurrencyOverrides[1].CurrencyCode, currencyOverrides[1].CurrencyCode);
        Assert.Equal(newCurrencyOverrides[1].Amount, currencyOverrides[1].Amount);

        Assert.Equal(expectedCurrencyOverridesCount, currencyOverrides.Count);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ReplaceMainPicture_WithNullOrEmptyOrWhitespaceStorageKey_ReturnsMainPictureStorageKeyRequiredFailure(string? storageKey)
    {
        // Arrange
        var product = new ProductBuilder().Build();

        var expectedStorageKey = product.MainPictureStorageKey;
        var expectedUrl = product.MainPictureUrl;

        // Act
        var result = product.ReplaceMainPicture(TestPictureUrl, storageKey!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.MainPictureStorageKeyRequired, result.Error!);

        Assert.Equal(expectedStorageKey, product.MainPictureStorageKey);
        Assert.Equal(expectedUrl, product.MainPictureUrl);
    }

    [Fact]
    public void ReplaceMainPicture_WithStorageKeyExceedingMaxLength_ReturnsMainPictureStorageKeyLengthExceededFailure()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        var storageKey = new string('A', Product.MaxMainPictureStorageKeyLength + 1);

        var expectedStorageKey = product.MainPictureStorageKey;
        var expectedUrl = product.MainPictureUrl;

        // Act
        var result = product.ReplaceMainPicture(TestPictureUrl, storageKey);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.MainPictureStorageKeyLengthExceeded, result.Error!);

        Assert.Equal(expectedStorageKey, product.MainPictureStorageKey);
        Assert.Equal(expectedUrl, product.MainPictureUrl);
    }

    [Fact]
    public void ReplaceMainPicture_WithStorageKeyExceedingMaxLengthBeforeTrimming_ReturnsSuccessAndUpdateStorageKey()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        var storageKeyBeforeTrimming = " " + new string('A', Product.MaxMainPictureStorageKeyLength) + " ";

        var expectedStorageKey = new string('A', Product.MaxMainPictureStorageKeyLength);

        // Act
        var result = product.ReplaceMainPicture(TestPictureUrl, storageKeyBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(expectedStorageKey, product.MainPictureStorageKey);
        Assert.Equal(TestPictureUrl, product.MainPictureUrl);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ReplaceMainPicture_WithNullOrEmptyOrWhitespaceUrl_ReturnsMainPictureUrlRequiredFailure(string? url)
    {
        // Arrange
        var product = new ProductBuilder().Build();

        var expectedStorageKey = product.MainPictureStorageKey;
        var expectedUrl = product.MainPictureUrl;

        // Act
        var result = product.ReplaceMainPicture(url!, "KEY");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.MainPictureUrlRequired, result.Error!);

        Assert.Equal(expectedStorageKey, product.MainPictureStorageKey);
        Assert.Equal(expectedUrl, product.MainPictureUrl);
    }

    [Fact]
    public void ReplaceMainPicture_WithUrlExceedingMaxLength_ReturnsMainPictureUrlLengthExceededFailure()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        var url = new string('A', Product.MaxMainPictureUrlLength + 1);

        var expectedStorageKey = product.MainPictureStorageKey;
        var expectedUrl = product.MainPictureUrl;

        // Act
        var result = product.ReplaceMainPicture(url, "KEY");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.MainPictureUrlLengthExceeded, result.Error!);

        Assert.Equal(expectedStorageKey, product.MainPictureStorageKey);
        Assert.Equal(expectedUrl, product.MainPictureUrl);
    }

    [Fact]
    public void ReplaceMainPicture_WithUrlExceedingMaxLengthBeforeTrimming_ReturnsSuccessAndUpdateUrl()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        var expectedUrl =
            $"{TestPictureUrl}/{new string(
                'A',
                Product.MaxMainPictureUrlLength - TestPictureUrl.Length - 1)}";

        var urlBeforeTrimming = $" {expectedUrl} ";
        var expectedStorageKey = "KEY";

        // Act
        var result = product.ReplaceMainPicture(urlBeforeTrimming, expectedStorageKey);

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(expectedStorageKey, product.MainPictureStorageKey);
        Assert.Equal(expectedUrl, product.MainPictureUrl);
    }

    [Theory]
    [InlineData("sss/sss/sss")]
    [InlineData("ftp://www.pic.com/")]
    public void ReplaceMainPicture_WithInvalidUrl_ReturnsMainPictureUrlInvalidFailure(string pictureUrl)
    {
        // Arrange & Act
        var product = new ProductBuilder().Build();

        var expectedStorageKey = product.MainPictureStorageKey;
        var expectedUrl = product.MainPictureUrl;

        // Act
        var result = product.ReplaceMainPicture(pictureUrl, "KEY");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.MainPictureUrlInvalid, result.Error);

        Assert.Equal(expectedStorageKey, product.MainPictureStorageKey);
        Assert.Equal(expectedUrl, product.MainPictureUrl);
    }

    [Theory]
    [InlineData("http://www.pic.com")]
    [InlineData("https://www.pic.com")]
    public void ReplaceMainPicture_WithValidUrlAndValidStorageKey_ReturnsSuccessAndUpdateBothStorageKeyAndUrl(string pictureUrl)
    {
        // Arrange
        var product = new ProductBuilder().Build();

        var expectedUrl = pictureUrl;
        var expectedStorageKey = "KEY";

        // Act
        var result = product.ReplaceMainPicture(pictureUrl, expectedStorageKey);


        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(expectedStorageKey, product.MainPictureStorageKey);
        Assert.Equal(expectedUrl, product.MainPictureUrl);
    }

    [Fact]
    public void GetExplicitPrice_WithNoOverrideForCurrency_ReturnsNull()
    {
        // Arrange
        var product = new ProductBuilder()
            .WithPriceOverrides([CurrencyPriceOverride.Create("usd", 10.0m).Value])
            .Build();

        // Act
        var price = product.GetExplicitPrice("egp");

        // Assert
        Assert.Null(price);
    }

    [Fact]
    public void GetExplicitPrice_WithValidExistentCurrencyCode_ReturnsDecimalCurrencyOverridePrice()
    {
        // Arrange
        var product = new ProductBuilder()
            .WithPriceOverrides([CurrencyPriceOverride.Create("usd", 10.0m).Value])
            .Build();

        var expectedCurrencyCode = "usd";
        var expectedPrice = 10.0m;

        // Act
        var price = product.GetExplicitPrice(expectedCurrencyCode);

        // Assert
        Assert.Equal(expectedPrice, price);
    }


    [Fact]
    public void GetExplicitPrice_WithUnnormalizedExistentCurrencyCode_ReturnsDecimalCurrencyOverridePrice()
    {
        // Arrange
        var product = new ProductBuilder()
            .WithPriceOverrides([CurrencyPriceOverride.Create("usd", 10.0m).Value])
            .Build();

        var unnormalizedCurrencyCode = " UsD ";
        var expectedCurrencyCode = "usd";
        var expectedPrice = 10.0m;

        // Act
        var price = product.GetExplicitPrice(unnormalizedCurrencyCode);

        // Assert
        Assert.Equal(expectedPrice, price);
        Assert.Equal(expectedCurrencyCode, product.PriceOverrides[0].CurrencyCode);
    }

}


public static class ProductTestExtensions
{
    public static Result UpdateProduct(
        this Product product,
        string sku = "AAA-12-BC",
        string name = "Shoes",
        string description = "Best Shoes",
        decimal basePrice = 1m,
        Guid? productBrandId = null,
        Guid? productTypeId = null,
        IEnumerable<CurrencyPriceOverride>? priceOverrides = null)
    {
        return product.Update(
            sku,
            name,
            description,
            basePrice,
            productBrandId ?? product.ProductBrandId,
            productTypeId ?? product.ProductTypeId,
            priceOverrides);
    }
}
