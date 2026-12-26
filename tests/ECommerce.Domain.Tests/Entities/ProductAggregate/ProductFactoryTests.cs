using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.Pricing;
using ECommerce.Domain.Entities.ProductAggregate;

namespace ECommerce.Domain.Tests.Entities.ProductAggregate;

public sealed class ProductFactoryTests
{
    private const string TestPictureUrl = "https://www.picture.com";

    [Fact]
    public void Create_WithInvalidId_ReturnsInvalidIdFailure()
    {
        // Arrange & Act
        var result = CreateProduct(id: Guid.Empty);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.InvalidId, result.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithNullOrEmptyOrWhitespaceSku_ReturnsSkuRequiredFailure(string? sku)
    {
        // Arrange & Act
        var result = CreateProduct(sku: sku!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.SkuRequired, result.Error);
    }

    [Fact]
    public void Create_WithSkuExceedingMaxLength_ReturnsSkuLengthExceededFailure()
    {
        // Arrange
        var sku = new string('A', Product.MaxSkuLength + 1);

        // Act
        var result = CreateProduct(sku: sku);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.SkuLengthExceeded, result.Error);
    }

    [Fact]
    public void Create_WithSkuExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var skuBeforeTrimming = " " + new string('A', Product.MaxSkuLength) + " ";
        var expectedSku = new string('A', Product.MaxSkuLength);

        // Act
        var result = CreateProduct(sku: skuBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedSku, result.Value.Sku);
    }

    [Fact]
    public void Create_WithInvalidSkuFormat_ReturnsSkuInvalidFormatFailure()
    {
        // Arrange & Act
        var result = CreateProduct(sku: "@AAA@");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.SkuInvalidFormat, result.Error);
    }

    [Theory]
    [InlineData("AAA-12-B")]
    [InlineData("aaa-12-b")]
    public void Create_WithValidSku_ReturnsSuccess(string sku)
    {
        // Arrange
        var expectedSku = sku.Trim().ToUpperInvariant();

        var id = Guid.NewGuid();
        var brandId = Guid.NewGuid();
        var typeId = Guid.NewGuid();

        // Act
        var result = CreateProduct(
            id:id,
            productBrandId:brandId,
            productTypeId: typeId,
            sku: sku);

        // Assert
        Assert.True(result.IsSuccess);

        var product = result.Value;

        Assert.Equal(expectedSku, product.Sku);

        Assert.Equal(id, product.Id);
        Assert.Equal(brandId, product.ProductBrandId);
        Assert.Equal(typeId, product.ProductTypeId);
    }


    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithNullOrEmptyOrWhitespaceName_ReturnsNameRequiredFailure(string? name)
    {
        // Arrange & Act
        var result = CreateProduct(name: name!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.NameRequired, result.Error);
    }

    [Fact]
    public void Create_WithNameExceedingMaxLength_ReturnsNameLengthExceededFailure()
    {
        // Arrange
        var name = new string('A', Product.MaxNameLength + 1);

        // Act
        var result = CreateProduct(name: name);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.NameLengthExceeded, result.Error);
    }

    [Fact]
    public void Create_WithNameExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var nameBeforeTrimming = " " + new string('A', Product.MaxNameLength) + " ";
        var expectedName = new string('A', Product.MaxNameLength);

        // Act
        var result = CreateProduct(name: nameBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedName, result.Value.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithNullOrEmptyOrWhitespaceDescription_ReturnsDescriptionRequiredFailure(string? description)
    {
        // Arrange & Act
        var result = CreateProduct(description: description!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.DescriptionRequired, result.Error);
    }

    [Fact]
    public void Create_WithDescriptionExceedingMaxLength_ReturnsDescriptionLengthExceededFailure()
    {
        // Arrange
        var description = new string('A', Product.MaxDescriptionLength + 1);

        // Act
        var result = CreateProduct(description: description);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.DescriptionLengthExceeded, result.Error);
    }

    [Fact]
    public void Create_WithDescriptionExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var descriptionBeforeTrimming = " " + new string('A', Product.MaxDescriptionLength) + " ";
        var expectedDescription = new string('A', Product.MaxDescriptionLength);

        // Act
        var result = CreateProduct(description: descriptionBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedDescription, result.Value.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithNullOrEmptyOrWhitespaceMainPictureUrl_ReturnsMainPictureUrlRequiredFailure(string? pictureUrl)
    {
        // Arrange & Act
        var result = CreateProduct(mainPictureUrl: pictureUrl!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.MainPictureUrlRequired, result.Error);
    }

    [Fact]
    public void Create_WithMainPictureUrlExceedingMaxLength_ReturnsMainPictureUrlLengthExceededFailure()
    {
        // Arrange
        var pictureUrl =
            $"{TestPictureUrl}/{new string(
                'A',
                Product.MaxMainPictureUrlLength + 1 - TestPictureUrl.Length)}";

        // Act
        var result = CreateProduct(mainPictureUrl: pictureUrl);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.MainPictureUrlLengthExceeded, result.Error);
    }

    [Fact]
    public void Create_WithMainPictureUrlExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        var expectedPictureUrl =
            $"{TestPictureUrl}/{new string(
                'A',
                Product.MaxMainPictureUrlLength - TestPictureUrl.Length - 1)}";

        var pictureUrlBeforeTrimming = $" {expectedPictureUrl} ";

        Assert.Equal(Product.MaxMainPictureUrlLength, expectedPictureUrl.Length);
        Assert.True(pictureUrlBeforeTrimming.Length > Product.MaxMainPictureUrlLength);

        var result = CreateProduct(mainPictureUrl: pictureUrlBeforeTrimming);

        Assert.True(result.IsSuccess);
        Assert.Equal(expectedPictureUrl, result.Value.MainPictureUrl);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithNullOrEmptyOrWhitespaceMainPictureStorageKey_ReturnsMainPictureStorageKeyRequiredFailure(string? pictureStorageKey)
    {
        // Arrange & Act
        var result = CreateProduct(mainPictureStorageKey: pictureStorageKey!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.MainPictureStorageKeyRequired, result.Error);
    }

    [Fact]
    public void Create_WithMainPictureStorageKeyExceedingMaxLength_ReturnsMainPictureStorageKeyLengthExceededFailure()
    {
        // Arrange
        var pictureStorageKey = new string('A', Product.MaxMainPictureStorageKeyLength + 1);

        // Act
        var result = CreateProduct(mainPictureStorageKey: pictureStorageKey);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.MainPictureStorageKeyLengthExceeded, result.Error);
    }

    [Fact]
    public void Create_WithMainPictureStorageKeyExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var pictureStorageKeyBeforeTrimming = " " + new string('A', Product.MaxMainPictureStorageKeyLength) + " ";
        var expectedPictureStorageKey = new string('A', Product.MaxMainPictureStorageKeyLength);

        // Act
        var result = CreateProduct(mainPictureStorageKey: pictureStorageKeyBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedPictureStorageKey, result.Value.MainPictureStorageKey);
    }

    [Theory]
    [InlineData("sss/sss/sss")]
    [InlineData("ftp://www.pic.com/")]
    public void Create_WithInvalidMainPictureUrl_ReturnsMainPictureUrlInvalidFailure(string pictureUrl)
    {
        // Arrange & Act
        var result = CreateProduct(mainPictureUrl: pictureUrl);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.MainPictureUrlInvalid, result.Error);
    }

    [Theory]
    [InlineData("http://www.pic.com")]
    [InlineData("https://www.pic.com")]
    public void Create_WithValidMainPictureUrlAndValidStorageKey_ReturnsSuccess(string pictureUrl)
    {
        // Arrange
        var expectedPictureUrl = pictureUrl;
        var expectedPictureStorageKey = "Key";

        // Act
        var result = CreateProduct(
            mainPictureUrl: expectedPictureUrl,
            mainPictureStorageKey : expectedPictureStorageKey);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedPictureUrl, result.Value.MainPictureUrl);
        Assert.Equal(expectedPictureStorageKey, result.Value.MainPictureStorageKey);
    }

    [Fact]
    public void Create_WithNegativeBasePrice_ReturnsNegativePriceFailure()
    {
        // Arrange & Act
        var result = CreateProduct(basePrice: -1.0m);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.NegativePrice, result.Error);
    }

    [Fact]
    public void Create_WithValidBasePrice_ReturnsSuccess()
    {
        // Arrange
        var price = 1000.0m;

        // Act
        var result = CreateProduct(basePrice: price);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(price, result.Value.BasePriceUsd);
    }

    [Fact]
    public void Create_WithBasePriceExceedingSupportedPrecision_ReturnsInvalidAmountScaleFailure()
    {
        // Arrange
        var price = 10.123m;

        // Act
        var result = CreateProduct(basePrice: price);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(PricingErrors.InvalidAmountScale, result.Error);
    }

    [Fact]
    public void Create_WithNullCurrencyPriceOverrides_ReturnsSuccess()
    {
        // Arrange & Act
        var result = CreateProduct(priceOverrides: null);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.PriceOverrides);
    }

    [Fact]
    public void Create_WithEmptyCurrencyPriceOverrides_ReturnsSuccess()
    {
        // Arrange
        var emptyCurrencyOverrides = Array.Empty<CurrencyPriceOverride>();

        // Act
        var result = CreateProduct(priceOverrides: emptyCurrencyOverrides);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.PriceOverrides);
        
    }

    [Fact]
    public void Create_WithDuplicatedCurrencyPriceOverrides_ReturnsDuplicateCurrencyPriceFailure()
    {
        // Arrange
        IEnumerable<CurrencyPriceOverride> duplicatedCurrencyOverrides = 
        [
            CurrencyPriceOverride.Create("usd", 10m).Value,
            CurrencyPriceOverride.Create("usd", 10m).Value,
        ];

        // Act
        var result = CreateProduct(priceOverrides: duplicatedCurrencyOverrides);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(PricingErrors.DuplicateCurrencyPrice, result.Error);        
    }

    [Fact]
    public void Create_WithSharedCurrencyPriceOverride_ReturnsSuccessAndCreatesIndependentInstances()
    {
        // Arrange
        var sharedOverride = CurrencyPriceOverride.Create("usd", 10m).Value!;

        // Act
        var firstResult = CreateProduct(priceOverrides: [sharedOverride]);

        var secondResult = CreateProduct(priceOverrides: [sharedOverride]);

        // Assert
        Assert.True(firstResult.IsSuccess);
        Assert.True(secondResult.IsSuccess);

        var firstOverride = firstResult.Value.PriceOverrides[0];
        var secondOverride = secondResult.Value.PriceOverrides[0];

        Assert.NotSame(sharedOverride, firstOverride);
        Assert.NotSame(sharedOverride, secondOverride);
        Assert.NotSame(firstOverride, secondOverride);

        Assert.Equal(sharedOverride.CurrencyCode, firstOverride.CurrencyCode);
        Assert.Equal(sharedOverride.Amount, firstOverride.Amount);

        Assert.Equal(sharedOverride.CurrencyCode, secondOverride.CurrencyCode);
        Assert.Equal(sharedOverride.Amount, secondOverride.Amount);
    }

    [Fact]
    public void Create_WithValidCurrencyPriceOverrides_ReturnsSuccess()
    {
        // Arrange
        List<CurrencyPriceOverride> expectedCurrencyOverrides =
        [
            CurrencyPriceOverride.Create("usd", 10m).Value,
            CurrencyPriceOverride.Create("egp", 10m).Value,
        ];

        var expectedCurrencyOverridesCount = 2;

        // Act
        var result = CreateProduct(priceOverrides: expectedCurrencyOverrides);

        // Assert
        Assert.True(result.IsSuccess);

        var product = result.Value;
        var currencyOverrides = product.PriceOverrides;

        Assert.Equal(expectedCurrencyOverrides[0].CurrencyCode, currencyOverrides[0].CurrencyCode);
        Assert.Equal(expectedCurrencyOverrides[0].Amount, currencyOverrides[0].Amount);

        Assert.Equal(expectedCurrencyOverrides[1].CurrencyCode, currencyOverrides[1].CurrencyCode);
        Assert.Equal(expectedCurrencyOverrides[1].Amount, currencyOverrides[1].Amount);

        Assert.Equal(expectedCurrencyOverridesCount, currencyOverrides.Count);
    }


    [Fact]
    public void Create_WithInvalidBrandId_ReturnsProductBrandRequiredFailure()
    {
        // Arrange
        var brandId = Guid.Empty;

        // Act
        var result = CreateProduct(productBrandId: brandId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ProductBrandRequired, result.Error);
    }

    [Fact]
    public void Create_WithInvalidTypeId_ReturnsProductTypeRequiredFailure()
    {
        // Arrange
        var typeId = Guid.Empty;

        // Act
        var result = CreateProduct(productTypeId: typeId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ProductTypeRequired, result.Error);
    }

    [Fact]
    public void Create_WithValidParameters_ReturnsSuccess()
    {
        // Arrange

        var id = Guid.NewGuid();
        var brandId = Guid.NewGuid();
        var typeId = Guid.NewGuid();

        var sku = "AAA";
        var name = "Shoes";
        var description = "Best Shoes";

        var price = 1000.0m;


        var mainPictureStorageKey = "SSS";
        var mainPictureUrl = "https://www.gomaa.com";

        List<CurrencyPriceOverride> initialCurrencyOverrides =
        [
            CurrencyPriceOverride.Create("usd", 10m).Value,
            CurrencyPriceOverride.Create("egp", 10m).Value,
        ];
        var expectedCurrencyOverridesCount = 2;

        // Act
        var result = Product.Create(
            id,
            sku,
            name,
            description,
            mainPictureUrl,
            mainPictureStorageKey,
            price,
            brandId,
            typeId,
            initialCurrencyOverrides);

        // Assert
        Assert.True(result.IsSuccess);

        var product = result.Value;

        Assert.Equal(id, product.Id);
        Assert.Equal(brandId, product.ProductBrandId);
        Assert.Equal(typeId, product.ProductTypeId);

        Assert.Equal(name, product.Name);
        Assert.Equal(sku, product.Sku);
        Assert.Equal(description, product.Description);

        Assert.Equal(price, product.BasePriceUsd);

        Assert.Equal(mainPictureUrl, product.MainPictureUrl);
        Assert.Equal(mainPictureStorageKey, product.MainPictureStorageKey);

        var currencyOverrides = product.PriceOverrides;

        Assert.Equal(initialCurrencyOverrides[0].CurrencyCode, currencyOverrides[0].CurrencyCode);
        Assert.Equal(initialCurrencyOverrides[0].Amount, currencyOverrides[0].Amount);

        Assert.Equal(initialCurrencyOverrides[1].CurrencyCode, currencyOverrides[1].CurrencyCode);
        Assert.Equal(initialCurrencyOverrides[1].Amount, currencyOverrides[1].Amount);

        Assert.Equal(expectedCurrencyOverridesCount, currencyOverrides.Count);
    }

    private static Result<Product> CreateProduct(
        Guid? id = null,
        string sku = "TestSKU",
        string name = "Product",
        string description = "AAAA",
        string mainPictureUrl = TestPictureUrl,
        string mainPictureStorageKey = "key",
        decimal basePrice = 1m,
        Guid? productBrandId = null,
        Guid? productTypeId = null,
        IEnumerable<CurrencyPriceOverride>? priceOverrides = null)
    {
        return Product.Create(
            id ?? Guid.NewGuid(),
            sku,
            name,
            description,
            mainPictureUrl,
            mainPictureStorageKey,
            basePrice,
            productBrandId ?? Guid.NewGuid(),
            productTypeId ?? Guid.NewGuid(),
            priceOverrides);
    }
}