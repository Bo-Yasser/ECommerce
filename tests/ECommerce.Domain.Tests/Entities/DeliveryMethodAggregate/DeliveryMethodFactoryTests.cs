using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.Pricing;

namespace ECommerce.Domain.Tests.Entities.DeliveryMethodAggregate;

public sealed class DeliveryMethodFactoryTests
{
    [Fact]
    public void Create_WithInvalidId_ReturnsInvalidIdFailure()
    {
        // Arrange
        var id = Guid.Empty;

        // Act
        var result = CreateDeliveryMethod(id: id);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(DeliveryMethodErrors.InvalidId, result.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithNullOrEmptyOrWhitespaceName_ReturnsNameRequiredFailure(string? name)
    {
        // Arrange & Act
        var result = CreateDeliveryMethod(name: name!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(DeliveryMethodErrors.NameRequired, result.Error);
    }

    [Fact]
    public void Create_WithNameExceedingMaxLength_ReturnsNameLengthExceededFailure()
    {
        // Arrange
        var name = new string('A', DeliveryMethod.MaxNameLength + 1);

        // Act
        var result = CreateDeliveryMethod(name: name);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(DeliveryMethodErrors.NameLengthExceeded, result.Error);
    }


    [Fact]
    public void Create_WithNameExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var nameBeforeTrimming = " " + new string('A', DeliveryMethod.MaxNameLength) + " ";
        var expectedName = new string('A', DeliveryMethod.MaxNameLength);

        // Act
        var result = CreateDeliveryMethod(name: nameBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedName, result.Value.Name);
    }


    [Fact]
    public void Create_WithNegativeBasePrice_ReturnsNegativePriceFailure()
    {
        // Arrange & Act
        var result = CreateDeliveryMethod(basePrice: -1.0m);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(DeliveryMethodErrors.NegativePrice, result.Error);
    }

    [Fact]
    public void Create_WithValidBasePrice_ReturnsSuccess()
    {
        // Arrange
        var price = 1000.0m;

        // Act
        var result = CreateDeliveryMethod(basePrice: price);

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
        var result = CreateDeliveryMethod(basePrice: price);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(PricingErrors.InvalidAmountScale, result.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithNullOrEmptyOrWhitespaceEstimatedDeliveryTime_ReturnsEstimatedDeliveryTimeRequiredFailure(string? estimatedDeliveryTime)
    {
        // Arrange & Act
        var result = CreateDeliveryMethod(estimatedDeliveryTime: estimatedDeliveryTime!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(DeliveryMethodErrors.EstimatedDeliveryTimeRequired, result.Error);
    }

    [Fact]
    public void Create_WithEstimatedDeliveryTimeExceedingMaxLength_ReturnsEstimatedDeliveryTimeLengthExceededFailure()
    {
        // Arrange
        var estimatedDeliveryTime = new string('A', DeliveryMethod.MaxDeliveryTimeLength + 1);

        // Act
        var result = CreateDeliveryMethod(estimatedDeliveryTime: estimatedDeliveryTime);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(DeliveryMethodErrors.EstimatedDeliveryTimeLengthExceeded, result.Error);
    }

    [Fact]
    public void Create_WithEstimatedDeliveryTimeExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var estimatedDeliveryTimeBeforeTrimming = " " + new string('A', DeliveryMethod.MaxDeliveryTimeLength) + " ";
        var expectedEstimatedDeliveryTime = new string('A', DeliveryMethod.MaxDeliveryTimeLength);

        // Act
        var result = CreateDeliveryMethod(estimatedDeliveryTime: estimatedDeliveryTimeBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedEstimatedDeliveryTime, result.Value.EstimatedDeliveryTime);
    }

    [Fact]
    public void Create_WithNullDescription_ReturnsSuccess()
    {
        // Arrange & Act
        var result = CreateDeliveryMethod(description: null);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Null(result.Value.Description);
    }

    [Fact]
    public void Create_WithDescriptionExceedingMaxLength_ReturnsDescriptionLengthExceededFailure()
    {
        // Arrange
        var description = new string('A', DeliveryMethod.MaxDescriptionLength + 1);

        // Act
        var result = CreateDeliveryMethod(description: description);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(DeliveryMethodErrors.DescriptionLengthExceeded, result.Error);
    }

    [Fact]
    public void Create_WithDescriptionExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var descriptionBeforeTrimming = " " + new string('A', DeliveryMethod.MaxDescriptionLength) + " ";
        var description = new string('A', DeliveryMethod.MaxDescriptionLength);

        // Act
        var result = CreateDeliveryMethod(description: descriptionBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(description, result.Value.Description);
    }


    [Fact]
    public void Create_WithNegativeDisplayOrder_ReturnsNegativeDisplayOrderFailure()
    {
        // Arrange
        var negativeDisplayOrder = -1;

        // Act
        var result = CreateDeliveryMethod(displayOrder: negativeDisplayOrder);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(DeliveryMethodErrors.NegativeDisplayOrder, result.Error);
    }

    [Fact]
    public void Create_WithDisplayOrderExceedingMaxDisplayOrderNumber_ReturnsDisplayOrderOutOfRangeFailure()
    {
        // Arrange
        var displayOrder = DeliveryMethod.MaxDisplayOrderNumber + 1;

        // Act
        var result = CreateDeliveryMethod(displayOrder: displayOrder);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(DeliveryMethodErrors.DisplayOrderOutOfRange, result.Error);
    }

    [Fact]
    public void Create_WithNullCurrencyPriceOverrides_ReturnsSuccess()
    {
        // Arrange & Act
        var result = CreateDeliveryMethod(priceOverrides: null);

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
        var result = CreateDeliveryMethod(priceOverrides: emptyCurrencyOverrides);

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
        var result = CreateDeliveryMethod(priceOverrides: duplicatedCurrencyOverrides);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(PricingErrors.DuplicateCurrencyPrice, result.Error);
    }

    [Fact]
    public void Create_WithSharedCurrencyPriceOverrides_ReturnsSuccessAndCreatesIndependentInstances()
    {
        // Arrange
        var sharedOverride = CurrencyPriceOverride.Create("usd", 1.0m).Value;

        // Act
        var firstResult = CreateDeliveryMethod(priceOverrides: [sharedOverride]);

        var secondResult = CreateDeliveryMethod(priceOverrides: [sharedOverride]);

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
        var result = CreateDeliveryMethod(priceOverrides: expectedCurrencyOverrides);

        // Assert
        Assert.True(result.IsSuccess);

        var currencyOverrides = result.Value.PriceOverrides;

        Assert.Equal(expectedCurrencyOverrides[0].CurrencyCode, currencyOverrides[0].CurrencyCode);
        Assert.Equal(expectedCurrencyOverrides[0].Amount, currencyOverrides[0].Amount);

        Assert.Equal(expectedCurrencyOverrides[1].CurrencyCode, currencyOverrides[1].CurrencyCode);
        Assert.Equal(expectedCurrencyOverrides[1].Amount, currencyOverrides[1].Amount);

        Assert.Equal(expectedCurrencyOverridesCount, currencyOverrides.Count);
    }

    [Fact]
    public void Create_WithValidParameters_ReturnsSuccess()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Express";
        var basePrice = 30.0m;
        var estimatedDeliveryTime = "1-2 Days";
        var description = "Express Delivery Method";
        var isAvailable = true;
        var displayOrder = 2;
        List<CurrencyPriceOverride> expectedCurrencyOverrides =
        [
            CurrencyPriceOverride.Create("usd", 10m).Value,
            CurrencyPriceOverride.Create("egp", 10m).Value,
        ];

        var expectedCurrencyOverridesCount = 2;

        // Act
        var result = DeliveryMethod.Create(
            id:id,
            name:name,
            basePrice:basePrice,
            estimatedDeliveryTime:estimatedDeliveryTime,
            description:description,
            isAvailable:isAvailable,
            displayOrder:displayOrder,
            priceOverrides: expectedCurrencyOverrides);

        // Assert
        Assert.True(result.IsSuccess);

        var deliveryMethod = result.Value;

        Assert.Equal(id, deliveryMethod.Id);
        Assert.Equal(name, deliveryMethod.Name);
        Assert.Equal(basePrice, deliveryMethod.BasePriceUsd);
        Assert.Equal(estimatedDeliveryTime, deliveryMethod.EstimatedDeliveryTime);
        Assert.Equal(description, deliveryMethod.Description);
        Assert.Equal(isAvailable, deliveryMethod.IsAvailable);
        Assert.Equal(displayOrder, deliveryMethod.DisplayOrder);

        var currencyOverrides = deliveryMethod.PriceOverrides;

        Assert.Equal(expectedCurrencyOverrides[0].CurrencyCode, currencyOverrides[0].CurrencyCode);
        Assert.Equal(expectedCurrencyOverrides[0].Amount, currencyOverrides[0].Amount);

        Assert.Equal(expectedCurrencyOverrides[1].CurrencyCode, currencyOverrides[1].CurrencyCode);
        Assert.Equal(expectedCurrencyOverrides[1].Amount, currencyOverrides[1].Amount);

        Assert.Equal(expectedCurrencyOverridesCount, currencyOverrides.Count);
    }

    private static Result<DeliveryMethod> CreateDeliveryMethod(
        Guid? id = null,
        string name = "Delivery Method 1",
        decimal basePrice = 1m,
        string estimatedDeliveryTime = "3-5 Days",
        string? description = null,
        bool isAvailable = true,
        int displayOrder = 0,
        IEnumerable<CurrencyPriceOverride>? priceOverrides = null)
    {
        return DeliveryMethod.Create(
            id ?? Guid.NewGuid(),
            name,
            basePrice,
            estimatedDeliveryTime,
            description,
            isAvailable,
            displayOrder,
            priceOverrides);
    }
}
