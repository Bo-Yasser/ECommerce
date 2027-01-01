using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Tests.Entities.BasketAggregate;

public sealed class BasketItemTests
{
    private const string TestPictureUrl = "https://www.picture.com";
    public static IEnumerable<TheoryDataRow<int, string>> ValidQuantitiesAndPictureUrls =>
    [
        new(BasketItem.MinQuantity, "http://www.picture.com"),
        new(BasketItem.MaxQuantity, "https://www.picture.com"),
        new(50, "http://www.picture.com"),
        new(50, "https://www.picture.com")
    ];


    [Fact]
    public void Create_WithInvalidProductId_ReturnsInvalidProductIdFailure()
    {
        // Arrange
        var productId = Guid.Empty;

        // Act
        var result = CreateBasketItem(productId: productId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.InvalidProductId, result.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithNullOrEmptyOrWhitespaceProductName_ReturnsProductNameRequiredFailure(string? productName)
    {
        // Arrange & Act
        var result = CreateBasketItem(productName: productName!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.ProductNameRequired, result.Error);
    }

    [Fact]
    public void Create_WithProductNameExceedingMaxLength_ReturnsProductNameLengthExceededFailure()
    {
        // Arrange
        var name = new string('A', BasketItem.MaxProductNameLength + 1);

        // Act
        var result = CreateBasketItem(productName: name);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.ProductNameLengthExceeded, result.Error);
    }

    [Fact]
    public void Create_WithProductNameExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var productNameBeforeTrimming = " " + new string('A', BasketItem.MaxProductNameLength) + " ";
        var expectedProductName = new string('A', BasketItem.MaxProductNameLength);

        // Act
        var result = CreateBasketItem(productName: productNameBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedProductName, result.Value.ProductName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithNullOrEmptyOrWhitespaceProductPictureUrl_ReturnsProductPictureUrlRequiredFailure(string? pictureUrl)
    {
        // Arrange & Act
        var result = CreateBasketItem(pictureUrl: pictureUrl!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.ProductPictureUrlRequired, result.Error);
    }

    [Fact]
    public void Create_WithProductPictureUrlExceedingMaxLength_ReturnsProductPictureUrlLengthExceededFailure()
    {
        // Arrange
        var pictureUrl =
            $"{TestPictureUrl}/{new string(
                'A',
                BasketItem.MaxProductPictureUrlLength - TestPictureUrl.Length + 1)}";

        // Act
        var result = CreateBasketItem(pictureUrl: pictureUrl);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.ProductPictureUrlLengthExceeded, result.Error);
    }

    [Fact]
    public void Create_WithProductPictureUrlExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var expectedPictureUrl =
            $"{TestPictureUrl}/{new string(
                'A',
                BasketItem.MaxProductPictureUrlLength - TestPictureUrl.Length - 1)}";

        var pictureUrlBeforeTrimming = $" {expectedPictureUrl} ";

        // Act
        var result = CreateBasketItem(pictureUrl: pictureUrlBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedPictureUrl, result.Value.PictureUrl);
    }

    [Theory]
    [InlineData("sss/sss/sss")]
    [InlineData("ftp://www.pic.com/")]
    public void Create_WithInvalidProductPictureUrl_ReturnsProductPictureUrlInvalidFailure(string url)
    {
        // Arrange & Act
        var result = CreateBasketItem(pictureUrl: url);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.ProductPictureUrlInvalid, result.Error);
    }

    [Theory]
    [InlineData(BasketItem.MinQuantity - 1)]
    [InlineData(BasketItem.MaxQuantity + 1)]
    public void Create_WithInvalidQuantity_ReturnsInvalidQuantityFailure(int quantity)
    {
        // Arrange & Act
        var result = CreateBasketItem(quantity: quantity);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.InvalidQuantity, result.Error);
    }

    [Theory]
    [MemberData(nameof(ValidQuantitiesAndPictureUrls))]
    public void Create_WithValidParameters_ReturnsSuccess(int quantity, string pictureUrl)
    {
        // Arrange
        var productId = Guid.NewGuid();
        var productName = "T-Shirt";

        // Act
        var result = BasketItem.Create(
            productId,
            productName,
            pictureUrl,
            quantity);

        // Assert
        Assert.True(result.IsSuccess);

        var basketItem = result.Value;

        Assert.Equal(productId, basketItem.ProductId);
        Assert.Equal(productName, basketItem.ProductName);
        Assert.Equal(pictureUrl, basketItem.PictureUrl);
        Assert.Equal(quantity, basketItem.Quantity);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Update_WithNullOrEmptyOrWhitespaceProductName_ReturnsProductNameRequiredFailure(string? productName)
    {
        // Arrange
        var basketItem = CreateValidBasketItem();

        // Act
        var result = basketItem.UpdateBasketItem(productName: productName!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.ProductNameRequired, result.Error);
    }

    [Fact]
    public void Update_WithProductNameExceedingMaxLength_ReturnsProductNameLengthExceededFailure()
    {
        // Arrange
        var basketItem = CreateValidBasketItem();
        var name = new string('A', BasketItem.MaxProductNameLength + 1);

        // Act
        var result = basketItem.UpdateBasketItem(productName: name);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.ProductNameLengthExceeded, result.Error);
    }

    [Fact]
    public void Update_WithProductNameExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var basketItem = CreateValidBasketItem();

        var productNameBeforeTrimming = " " + new string('A', BasketItem.MaxProductNameLength) + " ";
        var expectedProductName = new string('A', BasketItem.MaxProductNameLength);

        // Act
        var result = basketItem.UpdateBasketItem(productName: productNameBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedProductName, basketItem.ProductName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Update_WithNullOrEmptyOrWhitespaceProductPictureUrl_ReturnsProductPictureUrlRequiredFailure(string? pictureUrl)
    {
        // Arrange
        var basketItem = CreateValidBasketItem();

        // Act
        var result = basketItem.UpdateBasketItem(pictureUrl: pictureUrl!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.ProductPictureUrlRequired, result.Error);
    }

    [Fact]
    public void Update_WithProductPictureUrlExceedingMaxLength_ReturnsProductPictureUrlLengthExceededFailure()
    {
        // Arrange
        var basketItem = CreateValidBasketItem();

        var pictureUrl =
            $"{TestPictureUrl}/{new string(
                'A',
                BasketItem.MaxProductPictureUrlLength - TestPictureUrl.Length + 1)}";

        // Act
        var result = basketItem.UpdateBasketItem(pictureUrl: pictureUrl);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.ProductPictureUrlLengthExceeded, result.Error);
    }

    [Fact]
    public void Update_WithProductPictureUrlExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var basketItem = CreateValidBasketItem();

        var expectedPictureUrl =
            $"{TestPictureUrl}/{new string(
                'A',
                BasketItem.MaxProductPictureUrlLength - TestPictureUrl.Length - 1)}";

        var pictureUrlBeforeTrimming = $" {expectedPictureUrl} ";

        // Act
        var result = basketItem.UpdateBasketItem(pictureUrl: pictureUrlBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedPictureUrl, basketItem.PictureUrl);
    }

    [Theory]
    [InlineData("sss/sss/sss")]
    [InlineData("ftp://www.pic.com/")]
    public void Update_WithInvalidProductPictureUrl_ReturnsProductPictureUrlInvalidFailure(string url)
    {
        // Arrange
        var basketItem = CreateValidBasketItem();

        // Act
        var result = basketItem.UpdateBasketItem(pictureUrl: url);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.ProductPictureUrlInvalid, result.Error);
    }

    [Theory]
    [InlineData(BasketItem.MinQuantity - 1)]
    [InlineData(BasketItem.MaxQuantity + 1)]
    public void Update_WithInvalidQuantity_ReturnsInvalidQuantityFailure(int quantity)
    {
        // Arrange
        var basketItem = CreateValidBasketItem();

        // Act
        var result = basketItem.UpdateBasketItem(quantity: quantity);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.InvalidQuantity, result.Error);
    }

    [Theory]
    [MemberData(nameof(ValidQuantitiesAndPictureUrls))]
    public void Update_WithValidParameters_ReturnsSuccess(int quantity, string pictureUrl)
    {
        // Arrange
        var basketItem = CreateValidBasketItem();

        var productName = "Pants";

        // Act
        var result = basketItem.Update(
            productName,
            pictureUrl,
            quantity);

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(productName, basketItem.ProductName);
        Assert.Equal(pictureUrl, basketItem.PictureUrl);
        Assert.Equal(quantity, basketItem.Quantity);
    }

    [Theory]
    [InlineData(BasketItem.MinQuantity - 1)]
    [InlineData(BasketItem.MaxQuantity + 1)]
    public void SetQuantity_WithInvalidQuantity_ReturnsInvalidQuantityFailure(int quantity)
    {
        // Arrange
        var basketItem = CreateValidBasketItem();

        // Act
        var result = basketItem.SetQuantity(quantity: quantity);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.InvalidQuantity, result.Error);
    }

    [Fact]
    public void SetQuantity_WithValidQuantity_ReturnsSuccessAndUpdatesItemQuantity()
    {
        // Arrange
        var basketItem = CreateValidBasketItem();

        var validQuantity = 50;

        // Act
        var result = basketItem.SetQuantity(quantity: validQuantity);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(validQuantity, basketItem.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void IncreaseQuantity_WithZeroOrNegativeAmount_ReturnsInvalidQuantityIncrementFailure(int amount)
    {
        // Arrange
        var basketItem = CreateValidBasketItem();

        // Act
        var result = basketItem.IncreaseQuantity(amount: amount);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.InvalidQuantityIncrement, result.Error);
    }

    [Fact]
    public void IncreaseQuantity_WithAmountExceedingMaxQuantity_ReturnsQuantityTooHighFailure()
    {
        // Arrange
        var basketItem = CreateValidBasketItem();

        var amount = BasketItem.MaxQuantity;

        // Act
        var result = basketItem.IncreaseQuantity(amount: amount);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.QuantityTooHigh, result.Error);
    }

    [Fact]
    public void IncreaseQuantity_WithValidAmount_ReturnsSuccessAndIncreasesItemQuantityBySpecifiedAmount()
    {
        // Arrange
        var basketItem = CreateValidBasketItem();

        var amount = 10;
        var expectedQuantity = basketItem.Quantity + amount;

        // Act
        var result = basketItem.IncreaseQuantity(amount: amount);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedQuantity, basketItem.Quantity);
    }

    private static Result<BasketItem> CreateBasketItem(
        Guid? productId = null,
        string productName = "Shoes",
        string pictureUrl = TestPictureUrl,
        int quantity = 1)
    {
        return BasketItem.Create(
            productId ?? Guid.NewGuid(),
            productName,
            pictureUrl,
            quantity);
    }

    private static BasketItem CreateValidBasketItem() => CreateBasketItem().Value;
}

public static class BasketItemTestExtensions
{
    public static Result UpdateBasketItem(
        this BasketItem basketItem,
        string productName = "Shoes",
        string pictureUrl = "https://www.picture.com",
        int quantity = 1)
    {
        return basketItem.Update(
            productName,
            pictureUrl,
            quantity);
    }
}