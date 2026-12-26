using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.Pricing;

namespace ECommerce.Domain.Tests.Entities;

public sealed class CurrencyPriceOverrideTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithNullOrEmptyOrWhitespaceCurrencyCode_ReturnsInvalidCurrencyCodeFailure(string? currencyCode)
    {
        // Arrange & Act
        var result = CurrencyPriceOverride.Create(currencyCode!, 1.0m);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(PricingErrors.InvalidCurrencyCode, result.Error);
    }

    [Theory]
    [InlineData("USSS")]
    [InlineData("US")]
    [InlineData("U1D")]
    [InlineData("U-D")]
    [InlineData("ÜSD")]
    public void Create_WithCurrencyCodeNotExactlyThreeAsciiLetters_ReturnsInvalidCurrencyCodeFailure(string currencyCode)
    {
        // Arrange & Act
        var result = CurrencyPriceOverride.Create(currencyCode, 1.0m);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(PricingErrors.InvalidCurrencyCode, result.Error);
    }

    [Fact]
    public void Create_WithCurrencyCodeContainingWhitespaceAndMixedCase_ReturnsSuccessAndNormalizesCurrencyCode()
    {
        // Arrange
        var currencyCode = " UsD ";
        var expectedCurrencyCode = "usd";

        // Act
        var result = CurrencyPriceOverride.Create(currencyCode, 1.0m);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedCurrencyCode, result.Value.CurrencyCode);
    }

    [Fact]
    public void Create_WithNegativeAmount_ReturnsInvalidCurrencyPriceFailure()
    {
        // Arrange & Act
        var result = CurrencyPriceOverride.Create("USD", -1);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(PricingErrors.InvalidCurrencyPrice, result.Error);
    }

    [Fact]
    public void Create_WithInvalidAmountScale_ReturnsInvalidAmountScaleFailure()
    {
        // Arrange
        var invalidAmount = 1.111m;

        // Act
        var result = CurrencyPriceOverride.Create("USD", invalidAmount);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(PricingErrors.InvalidAmountScale, result.Error);
    }

    [Theory]
    [InlineData("usd", 0)]
    [InlineData("usd", 1000.11)]
    [InlineData("egp", 10000.2)]
    [InlineData("eur", 1223.78)]
    public void Create_WithValidCurrencyCodeAndValidAmount_ReturnsSuccess(string currencyCode, decimal amount)
    {
        // Arrange & Act
        var result = CurrencyPriceOverride.Create(currencyCode, amount);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(currencyCode, result.Value.CurrencyCode);
        Assert.Equal(amount, result.Value.Amount);
    }
}
