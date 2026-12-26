using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.Pricing;
using ECommerce.Domain.Tests.TestData.Builders;

namespace ECommerce.Domain.Tests.Entities.DeliveryMethodAggregate;

public sealed class DeliveryMethodTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Update_WithNullOrEmptyOrWhitespaceName_ReturnsNameRequiredFailure(string? name)
    {
        // Arrange
        var deliveryMethod = new DeliveryMethodBuilder().Build();

        // Act
        var result = deliveryMethod.UpdateDeliveryMethod(name: name!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(DeliveryMethodErrors.NameRequired, result.Error);
    }

    [Fact]
    public void Update_WithNameExceedingMaxLength_ReturnsNameLengthExceededFailure()
    {
        // Arrange
        var deliveryMethod = new DeliveryMethodBuilder().Build();

        var name = new string('A', DeliveryMethod.MaxNameLength + 1);

        // Act
        var result = deliveryMethod.UpdateDeliveryMethod(name: name);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(DeliveryMethodErrors.NameLengthExceeded, result.Error);
    }

    [Fact]
    public void Update_WithNameExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var deliveryMethod = new DeliveryMethodBuilder().Build();

        var nameBeforeTrimming = " " + new string('A', DeliveryMethod.MaxNameLength) + " ";
        var expectedName = new string('A', DeliveryMethod.MaxNameLength);

        // Act
        var result = deliveryMethod.UpdateDeliveryMethod(name: nameBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedName, deliveryMethod.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Update_WithNullOrEmptyOrWhitespaceEstimatedDeliveryTime_ReturnsEstimatedDeliveryTimeRequiredFailure(string? estimatedDeliveryTime)
    {
        // Arrange
        var deliveryMethod = new DeliveryMethodBuilder().Build();

        // Act
        var result = deliveryMethod.UpdateDeliveryMethod(estimatedDeliveryTime: estimatedDeliveryTime!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(DeliveryMethodErrors.EstimatedDeliveryTimeRequired, result.Error);
    }

    [Fact]
    public void Update_WithEstimatedDeliveryTimeExceedingMaxLength_ReturnsEstimatedDeliveryTimeLengthExceededFailure()
    {
        // Arrange
        var deliveryMethod = new DeliveryMethodBuilder().Build();

        var estimatedDeliveryTime = new string('A', DeliveryMethod.MaxDeliveryTimeLength + 1);

        // Act
        var result = deliveryMethod.UpdateDeliveryMethod(estimatedDeliveryTime: estimatedDeliveryTime);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(DeliveryMethodErrors.EstimatedDeliveryTimeLengthExceeded, result.Error);
    }

    [Fact]
    public void Update_WithEstimatedDeliveryTimeExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var deliveryMethod = new DeliveryMethodBuilder().Build();

        var estimatedDeliveryTimeBeforeTrimming = " " + new string('A', DeliveryMethod.MaxDeliveryTimeLength) + " ";
        var expectedEstimatedDeliveryTime = new string('A', DeliveryMethod.MaxDeliveryTimeLength);

        // Act
        var result = deliveryMethod.UpdateDeliveryMethod(estimatedDeliveryTime: estimatedDeliveryTimeBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedEstimatedDeliveryTime, deliveryMethod.EstimatedDeliveryTime);
    }

    [Fact]
    public void Update_WithNullDescription_ReturnsSuccessAndSetTheDescriptionToNull()
    {
        // Arrange
        var createResult = DeliveryMethod.Create(
            Guid.NewGuid(),
            "Delivery Method 1",
            1m,
            "3-5 Days",
            description: "Existing description");

        Assert.True(createResult.IsSuccess);

        var deliveryMethod = createResult.Value;

        // Act
        var result = deliveryMethod.UpdateDeliveryMethod(description: null);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Null(deliveryMethod.Description);
    }

    [Fact]
    public void Update_WithDescriptionExceedingMaxLength_ReturnsDescriptionLengthExceededFailure()
    {
        // Arrange
        var deliveryMethod = new DeliveryMethodBuilder().Build();

        var description = new string('A', DeliveryMethod.MaxDescriptionLength + 1);

        // Act
        var result = deliveryMethod.UpdateDeliveryMethod(description: description);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(DeliveryMethodErrors.DescriptionLengthExceeded, result.Error);
    }

    [Fact]
    public void Update_WithDescriptionExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var deliveryMethod = new DeliveryMethodBuilder().Build();

        var descriptionBeforeTrimming = " " + new string('A', DeliveryMethod.MaxDescriptionLength) + " ";
        var expectedDescription = new string('A', DeliveryMethod.MaxDescriptionLength);

        // Act
        var result = deliveryMethod.UpdateDeliveryMethod(description: descriptionBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedDescription, deliveryMethod.Description);
    }

    [Fact]
    public void Update_WithNegativeBasePrice_ReturnsNegativePriceFailure()
    {
        // Arrange
        var deliveryMethod = new DeliveryMethodBuilder().Build();

        // Act
        var result = deliveryMethod.UpdateDeliveryMethod(basePrice: -1.0m);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(DeliveryMethodErrors.NegativePrice, result.Error);
    }

    [Fact]
    public void Update_WithValidBasePrice_ReturnsSuccess()
    {
        // Arrange
        var deliveryMethod = new DeliveryMethodBuilder().Build();
        var expectedPrice = 1000.0m;

        // Act
        var result = deliveryMethod.UpdateDeliveryMethod(basePrice: expectedPrice);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedPrice, deliveryMethod.BasePriceUsd);
    }

    [Fact]
    public void Update_WithBasePriceExceedingSupportedPrecision_ReturnsInvalidAmountScaleFailure()
    {
        // Arrange
        var deliveryMethod = new DeliveryMethodBuilder().Build();

        // Act
        var result = deliveryMethod.UpdateDeliveryMethod(basePrice: 10.123m);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(PricingErrors.InvalidAmountScale, result.Error);
    }

    [Fact]
    public void Update_WithNegativeDisplayOrder_ReturnsNegativeDisplayOrderFailure()
    {
        // Arrange
        var deliveryMethod = new DeliveryMethodBuilder().Build();

        // Act
        var result = deliveryMethod.UpdateDeliveryMethod(displayOrder: -1);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(DeliveryMethodErrors.NegativeDisplayOrder, result.Error);
    }

    [Fact]
    public void Update_WithDisplayOrderExceedingMaxDisplayOrderNumber_ReturnsDisplayOrderOutOfRangeFailure()
    {
        // Arrange
        var deliveryMethod = new DeliveryMethodBuilder().Build();
        var displayOrder = DeliveryMethod.MaxDisplayOrderNumber + 1;

        // Act
        var result = deliveryMethod.UpdateDeliveryMethod(displayOrder: displayOrder);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(DeliveryMethodErrors.DisplayOrderOutOfRange, result.Error);
    }

    [Fact]
    public void Update_WithNullCurrencyPriceOverrides_ReturnsSuccess()
    {
        // Arrange
        List<CurrencyPriceOverride> initialCurrencyOverrides =
        [
            CurrencyPriceOverride.Create("usd", 10m).Value,
            CurrencyPriceOverride.Create("egp", 20m).Value
        ];

        var initialCurrencyOverridesCount = 2;

        var deliveryMethod = new DeliveryMethodBuilder()
            .WithPriceOverrides(initialCurrencyOverrides)
            .Build();

        // Act
        var result = deliveryMethod.UpdateDeliveryMethod(priceOverrides: null);


        // Assert
        Assert.True(result.IsSuccess);

        var currencyOverrides = deliveryMethod.PriceOverrides.ToList();

        Assert.Equal(initialCurrencyOverrides[0].CurrencyCode, currencyOverrides[0].CurrencyCode);
        Assert.Equal(initialCurrencyOverrides[0].Amount, currencyOverrides[0].Amount);

        Assert.Equal(initialCurrencyOverrides[1].CurrencyCode, currencyOverrides[1].CurrencyCode);
        Assert.Equal(initialCurrencyOverrides[1].Amount, currencyOverrides[1].Amount);

        Assert.Equal(initialCurrencyOverridesCount, currencyOverrides.Count);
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

        var deliveryMethod = new DeliveryMethodBuilder()
            .WithPriceOverrides(initialCurrencyOverrides)
            .Build();

        // Act
        var emptyCurrencyOverrides = Array.Empty<CurrencyPriceOverride>();
        var result = deliveryMethod.UpdateDeliveryMethod(priceOverrides: emptyCurrencyOverrides);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(deliveryMethod.PriceOverrides);
    }

    [Fact]
    public void Update_WithDuplicatedCurrencyPriceOverrides_ReturnsDuplicateCurrencyPriceFailure()
    {
        // Arrange
        var deliveryMethod = new DeliveryMethodBuilder().Build();

        IEnumerable<CurrencyPriceOverride> duplicatedCurrencyOverrides =
        [
            CurrencyPriceOverride.Create("usd", 10m).Value,
            CurrencyPriceOverride.Create("usd", 10m).Value
        ];

        // Act
        var result = deliveryMethod.UpdateDeliveryMethod(priceOverrides: duplicatedCurrencyOverrides);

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

        var deliveryMethod = new DeliveryMethodBuilder()
            .WithPriceOverrides(initialCurrencyOverrides)
            .Build();

        // Act
        List<CurrencyPriceOverride> requestedCurrencyOverrides =
            [CurrencyPriceOverride.Create("usd", 10m).Value];

        var result = deliveryMethod.UpdateDeliveryMethod(priceOverrides: requestedCurrencyOverrides);
        var expectedCurrencyOverridesCount = 1;

        // Assert
        Assert.True(result.IsSuccess);

        var currencyOverrides = deliveryMethod.PriceOverrides;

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
        var deliveryMethod = new DeliveryMethodBuilder()
            .WithPriceOverrides(
            [
                CurrencyPriceOverride.Create("usd", 10.0m).Value,
                CurrencyPriceOverride.Create("egp", 10.0m).Value
            ])
            .Build();

        var existingUsdOverride = deliveryMethod.PriceOverrides
            .Single(price => price.CurrencyCode == "usd");

        var existingEgpOverride = deliveryMethod.PriceOverrides
            .Single(price => price.CurrencyCode == "egp");

        CurrencyPriceOverride[] requestedCurrencyOverrides =
        [
            CurrencyPriceOverride.Create("usd", 10.0m).Value,
            CurrencyPriceOverride.Create("egp", 20.0m).Value
        ];

        // Act
        var result = deliveryMethod.UpdateDeliveryMethod(priceOverrides: requestedCurrencyOverrides);

        // Assert
        Assert.True(result.IsSuccess);

        var updatedUsdOverride = deliveryMethod.PriceOverrides
            .Single(price => price.CurrencyCode == "usd");

        var updatedEgpOverride = deliveryMethod.PriceOverrides
            .Single(price => price.CurrencyCode == "egp");

        Assert.Same(existingUsdOverride, updatedUsdOverride);
        Assert.Same(existingEgpOverride, updatedEgpOverride);

        Assert.Equal(10.0m, updatedUsdOverride.Amount);
        Assert.Equal(20.0m, updatedEgpOverride.Amount);

        Assert.Equal(2, deliveryMethod.PriceOverrides.Count);
    }

    [Fact]
    public void Update_WithSharedCurrencyPriceOverride_ReturnsSuccessAndCreatesIndependentInstances()
    {
        // Arrange
        var firstDeliveryMethod = new DeliveryMethodBuilder().Build();
        var secondDeliveryMethod = new DeliveryMethodBuilder().Build();

        // Act
        var sharedOverride = CurrencyPriceOverride.Create("usd", 10.0m).Value;

        var firstResult = firstDeliveryMethod.UpdateDeliveryMethod(priceOverrides: [sharedOverride]);
        var secondResult = secondDeliveryMethod.UpdateDeliveryMethod(priceOverrides: [sharedOverride]);

        // Assert
        Assert.True(firstResult.IsSuccess);
        Assert.True(secondResult.IsSuccess);

        var firstOverride = firstDeliveryMethod.PriceOverrides[0];
        var secondOverride = secondDeliveryMethod.PriceOverrides[0];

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

        var deliveryMethod = new DeliveryMethodBuilder()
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

        var result = deliveryMethod.UpdateDeliveryMethod(priceOverrides: expectedCurrencyOverrides);
        var expectedCurrencyOverridesCount = 4;

        // Assert
        Assert.True(result.IsSuccess);

        var currencyOverrides = deliveryMethod.PriceOverrides;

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
        var deliveryMethod = new DeliveryMethodBuilder().Build();

        var id = deliveryMethod.Id;
        var newName = "Express";
        var newBasePrice = 30.0m;
        var newEstimatedDeliveryTime = "1-2 Days";
        var newDescription = "Express Delivery Method";
        var isAvailable = false;
        var newDisplayOrder = 2;
        List<CurrencyPriceOverride> newCurrencyOverrides =
        [
            CurrencyPriceOverride.Create("usd", 10m).Value,
            CurrencyPriceOverride.Create("egp", 10m).Value,
        ];


        // Act
        var result = deliveryMethod.Update(
            newName,
            newBasePrice,
            newEstimatedDeliveryTime,
            newDescription,
            isAvailable,
            newDisplayOrder,
            newCurrencyOverrides);

        var expectedCurrencyOverridesCount = 2;

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(id, deliveryMethod.Id);
        Assert.Equal(newName, deliveryMethod.Name);
        Assert.Equal(newBasePrice, deliveryMethod.BasePriceUsd);
        Assert.Equal(newEstimatedDeliveryTime, deliveryMethod.EstimatedDeliveryTime);
        Assert.Equal(newDescription, deliveryMethod.Description);
        Assert.Equal(isAvailable, deliveryMethod.IsAvailable);
        Assert.Equal(newDisplayOrder, deliveryMethod.DisplayOrder);

        var currencyOverrides = deliveryMethod.PriceOverrides;

        Assert.Equal(newCurrencyOverrides[0].CurrencyCode, currencyOverrides[0].CurrencyCode);
        Assert.Equal(newCurrencyOverrides[0].Amount, currencyOverrides[0].Amount);

        Assert.Equal(newCurrencyOverrides[1].CurrencyCode, currencyOverrides[1].CurrencyCode);
        Assert.Equal(newCurrencyOverrides[1].Amount, currencyOverrides[1].Amount);

        Assert.Equal(expectedCurrencyOverridesCount, currencyOverrides.Count);
    }

    [Fact]
    public void GetExplicitPrice_WithNoOverrideForCurrency_ReturnsNull()
    {
        // Arrange
        var deliveryMethod = new DeliveryMethodBuilder()
            .WithPriceOverrides([CurrencyPriceOverride.Create("usd", 10.0m).Value])
            .Build();

        // Act
        var price = deliveryMethod.GetExplicitPrice("egp");

        // Assert
        Assert.Null(price);
    }

    [Fact]
    public void GetExplicitPrice_WithValidExistentCurrencyCode_ReturnsDecimalCurrencyOverridePrice()
    {
        // Arrange
        var deliveryMethod = new DeliveryMethodBuilder()
            .WithPriceOverrides([CurrencyPriceOverride.Create("usd", 10.0m).Value])
            .Build();

        var expectedCurrencyCode = "usd";
        var expectedPrice = 10.0m;

        // Act
        var price = deliveryMethod.GetExplicitPrice(expectedCurrencyCode);

        // Assert
        Assert.Equal(expectedPrice, price);
    }


    [Fact]
    public void GetExplicitPrice_WithUnnormalizedExistentCurrencyCode_ReturnsDecimalCurrencyOverridePrice()
    {
        // Arrange
        var deliveryMethod = new DeliveryMethodBuilder()
            .WithPriceOverrides([CurrencyPriceOverride.Create("usd", 10.0m).Value])
            .Build();

        var unnormalizedCurrencyCode = " UsD ";
        var expectedCurrencyCode = "usd";
        var expectedPrice = 10.0m;

        // Act
        var price = deliveryMethod.GetExplicitPrice(unnormalizedCurrencyCode);

        // Assert
        Assert.Equal(expectedPrice, price);
        Assert.Equal(expectedCurrencyCode, deliveryMethod.PriceOverrides[0].CurrencyCode);
    }
}
public static class DeliveryMethodTestExtensions
{
    public static Result UpdateDeliveryMethod(
        this DeliveryMethod deliveryMethod,
        string name = "Delivery Method 1",
        decimal basePrice = 1m,
        string estimatedDeliveryTime = "3-5 Days",
        string? description = null,
        bool isAvailable = true,
        int displayOrder = 0,
        IEnumerable<CurrencyPriceOverride>? priceOverrides = null)
    {
        return deliveryMethod.Update(
            name,
            basePrice,
            estimatedDeliveryTime,
            description,
            isAvailable,
            displayOrder,
            priceOverrides);
    }
}