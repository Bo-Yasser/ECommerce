using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Tests.Entities.BasketAggregate;

public sealed class BasketTests
{
    public static IEnumerable<TheoryDataRow<Guid>> ProductIdsNotInBasket =>
    [
        new(Guid.NewGuid()),
        new(Guid.Empty)
    ];

    [Fact]
    public void CreateEmpty_WithInvalidBuyerId_ReturnsInvalidBuyerIdFailure()
    {
        // Arrange
        var buyerId = Guid.Empty;

        // Act
        var result = Basket.CreateEmpty(buyerId: buyerId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.InvalidBuyerId, result.Error);
    }

    [Fact]
    public void CreateEmpty_WithValidParameters_ReturnsSuccess()
    {
        // Arrange
        var buyerId = Guid.NewGuid();

        // Act
        var result = Basket.CreateEmpty(buyerId: buyerId);

        // Assert
        Assert.True(result.IsSuccess);

        var basket = result.Value;

        Assert.Equal(buyerId, basket.BuyerId);
        Assert.Empty(basket.Items);
    }

    [Fact]
    public void AddItem_WithNonexistentProductId_ReturnsSuccessAndCreatesNewBasketItem()
    {
        // Arrange
        var basketWithItem = CreateBasketWithItem();

        var basket = basketWithItem.Basket;
        var initialItem = basketWithItem.Item;

        var newItemProductId = Guid.NewGuid();
        var newItemProductName = "T-Shirt";
        var newItemProductPictureUrl = "https://www.pic.com/1";
        var newItemQuantity = 3;

        // Act
        var result = basket.AddItem(
            newItemProductId,
            newItemProductName,
            newItemProductPictureUrl,
            newItemQuantity);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(2, basket.Items.Count);

        var newItem = basket.Items.Single(i => i.ProductId == newItemProductId);

        Assert.Equal(newItemProductId, newItem.ProductId);
        Assert.Equal(newItemProductName, newItem.ProductName);
        Assert.Equal(newItemProductPictureUrl, newItem.PictureUrl);
        Assert.Equal(newItemQuantity, newItem.Quantity);

        Assert.Same(
            initialItem,
            basket.Items.Single(i => i.ProductId == initialItem.ProductId));
    }

    [Fact]
    public void AddItem_WithExistingProductId_ReturnsSuccessAndIncreasesExistingBasketItemQuantityBySpecifiedAmount()
    {
        // Arrange
        var basketWithItem = CreateBasketWithItem();

        var basket = basketWithItem.Basket;
        var initialItem = basketWithItem.Item;

        var expectedProductName = initialItem.ProductName;
        var expectedPictureUrl = initialItem.PictureUrl;
        var expectedItemQuantity = initialItem.Quantity + 2;

        // Act
        var result = basket.AddItem(
            initialItem.ProductId,
            "T-Shirt",
            "https://www.cida.com",
            2);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Single(basket.Items);

        var item = basket.Items.Single(i => i.ProductId == initialItem.ProductId);

        Assert.Same(initialItem, item);

        Assert.Equal(expectedProductName, item.ProductName);
        Assert.Equal(expectedPictureUrl, item.PictureUrl);
        Assert.Equal(expectedItemQuantity, item.Quantity);
    }

    [Fact]
    public void AddItem_WithExistingProductIdAndAdditionExceedingMaxQuantity_ReturnsQuantityTooHighFailure()
    {
        // Arrange
        var basketWithItem = CreateBasketWithItem(itemQuantity: BasketItem.MaxQuantity - 1);

        var basket = basketWithItem.Basket;
        var item = basketWithItem.Item;

        // Act
        var result = basket.AddItem(
            item.ProductId,
            item.ProductName,
            item.PictureUrl,
            quantity: 2);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.QuantityTooHigh, result.Error);

        Assert.Same(item, Assert.Single(basket.Items));
    }

    [Fact]
    public void AddItem_WithInvalidProductId_ReturnsInvalidProductIdFailure()
    {
        // Arrange
        var basketWithItem = CreateBasketWithItem();

        var basket = basketWithItem.Basket;
        var item = basketWithItem.Item;

        // Act
        var result = basket.AddItem(
            Guid.Empty,
            "T-Shirt",
            "https://www.cida.com",
            1);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.InvalidProductId, result.Error);

        Assert.Same(item, Assert.Single(basket.Items));
    }

    [Theory]
    [MemberData(nameof(ProductIdsNotInBasket))]
    public void RemoveItem_WithProductIdNotInBasket_ReturnsItemNotFoundFailure(Guid id)
    {
        // Arrange
        var basketWithItem = CreateBasketWithItem();

        var basket = basketWithItem.Basket;

        // Act
        var result = basket.RemoveItem(id);

        // Assert
        Assert.True(result.IsFailure);

        Assert.Equal(BasketErrors.ItemNotFound, result.Error);
        Assert.Single(basket.Items);
    }

    [Fact]
    public void RemoveItem_WithExistingProductId_ReturnsSuccessAndRemoveTheSpecifiedItem()
    {
        // Arrange
        var basket = Basket.CreateEmpty(Guid.NewGuid()).Value;

        var firstItemProductId = Guid.NewGuid();
        var firstItemProductName = "Shoes";
        var firstItemProductPictureUrl = "https://www.picture.com";
        var firstItemInitialQuantity = 2;

        var firstItemResult = basket.AddItem(
            firstItemProductId,
            firstItemProductName,
            firstItemProductPictureUrl,
            firstItemInitialQuantity);

        Assert.True(firstItemResult.IsSuccess);

        var secondItemProductId = Guid.NewGuid();
        var secondItemResult = basket.AddItem(
            secondItemProductId,
            "T-Shirt",
            "https://www.pico.com",
            7);

        Assert.True(secondItemResult.IsSuccess);

        var firstItem = basket.Items.Single(i => i.ProductId == firstItemProductId);
        var secondItem = basket.Items.Single(i => i.ProductId == secondItemProductId);
        // Act
        var result = basket.RemoveItem(secondItem.ProductId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Same(firstItem, Assert.Single(basket.Items));
        Assert.DoesNotContain(secondItem, basket.Items);
    }

    [Fact]
    public void UpdateItemQuantity_WithNonexistentProductId_ReturnsItemNotFoundFailure()
    {
        // Arrange
        var basketWithItem = CreateBasketWithItem();
        var basket = basketWithItem.Basket;

        // Act
        var result = basket.UpdateItemQuantity(Guid.NewGuid(), 3);

        // Assert
        Assert.True(result.IsFailure);

        Assert.Equal(BasketErrors.ItemNotFound, result.Error);
        Assert.Single(basket.Items);
    }
    [Fact]
    public void UpdateItemQuantity_WithExistingProductIdAndValidNewQuantity_ReturnsSuccessAndUpdateTheSpecifiedItemQuantity()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var basketWithItem = CreateBasketWithItem(itemProductId: productId);

        var basket = basketWithItem.Basket;
        var item = basketWithItem.Item;

        // Act
        var newQuantity = 3;
        var result = basket.UpdateItemQuantity(item.ProductId, newQuantity);

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(newQuantity, item.Quantity);
        Assert.Equal(productId, item.ProductId);

        Assert.Same(item, Assert.Single(basket.Items));
    }

    [Theory]
    [InlineData(BasketItem.MaxQuantity + 1)]
    [InlineData(BasketItem.MinQuantity - 1)]
    public void UpdateItemQuantity_WithExistingProductIdAndInvalidNewQuantity_ReturnsInvalidQuantityFailure(int quantity)
    {
        // Arrange
        var expectedQuantity = 1;

        var basketWithItem = CreateBasketWithItem(
            itemProductId: Guid.NewGuid(),
            itemQuantity: expectedQuantity);

        var basket = basketWithItem.Basket;
        var item = basketWithItem.Item;

        // Act
        var result = basket.UpdateItemQuantity(item.ProductId, quantity);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.InvalidQuantity, result.Error);

        Assert.Equal(expectedQuantity, item.Quantity);
        Assert.Same(item, Assert.Single(basket.Items));
    }

    [Fact]
    public void MergeFrom_WithSameBuyerId_ReturnsCannotMergeSameBuyerFailure()
    {
        // Arrange
        var buyerId = Guid.NewGuid();

        var mainBasketWithItem = CreateBasketWithItem(buyerId: buyerId);
        var mainBasket = mainBasketWithItem.Basket;
        var mainBasketItem = mainBasketWithItem.Item;

        var otherBasketWithItem = CreateBasketWithItem(buyerId: buyerId);
        var otherBasket = otherBasketWithItem.Basket;

        // Act
        var result = mainBasket.MergeFrom(otherBasket);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BasketErrors.CannotMergeSameBuyer, result.Error);

        Assert.Same(mainBasketItem, Assert.Single(mainBasket.Items));
    }

    [Fact]
    public void MergeFrom_WithMatchingProductInBothBaskets_ReturnsSuccessAndIncreasesMainBasketItemQuantity()
    {
        // Arrange
        var mainBasketBuyerId = Guid.NewGuid();

        var itemProductId = Guid.NewGuid();
        var itemProductName = "Shoes";
        var itemProductPictureUrl = "https://www.picture.com";
        var itemInitialQuantity = 2;

        var mainBasketWithItem = CreateBasketWithItem(
            buyerId: mainBasketBuyerId,
            itemProductId: itemProductId,
            itemProductName: itemProductName,
            itemProductPictureUrl: itemProductPictureUrl,
            itemQuantity: itemInitialQuantity);

        var mainBasket = mainBasketWithItem.Basket;
        var mainBasketItem = mainBasketWithItem.Item;

        var newItemQuantity = 3;
        var otherBasketWithItem = CreateBasketWithItem(
            buyerId: Guid.NewGuid(),
            itemProductId: itemProductId,
            itemProductName: "T-Shirt",
            itemProductPictureUrl: "https://www.pico.com",
            itemQuantity: newItemQuantity);

        var otherBasket = otherBasketWithItem.Basket;
        var otherBasketItem = otherBasketWithItem.Item;

        var expectedQuantity = itemInitialQuantity + newItemQuantity;

        // Act
        var result = mainBasket.MergeFrom(otherBasket);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Same(mainBasketItem, Assert.Single(mainBasket.Items));

        var item = mainBasket.Items.Single(i => i.ProductId == otherBasketItem.ProductId);

        Assert.Equal(itemProductId, item.ProductId);
        Assert.Equal(itemProductName, item.ProductName);
        Assert.Equal(itemProductPictureUrl, item.PictureUrl);
        Assert.Equal(expectedQuantity, item.Quantity);
    }

    [Fact]
    public void MergeFrom_WithExistingItemAndCombinedQuantityExceedingMaxQuantity_ReturnsSuccessAndClampsQuantityToMaxQuantity()
    {
        // Arrange
        var mainBasketBuyerId = Guid.NewGuid();

        var itemProductId = Guid.NewGuid();
        var itemProductName = "Shoes";
        var itemProductPictureUrl = "https://www.picture.com";
        var itemInitialQuantity = 2;

        var mainBasketWithItem = CreateBasketWithItem(
            buyerId: mainBasketBuyerId,
            itemProductId: itemProductId,
            itemProductName: itemProductName,
            itemProductPictureUrl: itemProductPictureUrl,
            itemQuantity: itemInitialQuantity);

        var mainBasket = mainBasketWithItem.Basket;
        var mainBasketItem = mainBasketWithItem.Item;

        var otherBasketWithItem = CreateBasketWithItem(
            buyerId: Guid.NewGuid(),
            itemProductId: itemProductId,
            itemProductName: "T-Shirt",
            itemProductPictureUrl: "https://www.pico.com",
            itemQuantity: BasketItem.MaxQuantity - 1);

        var otherBasket = otherBasketWithItem.Basket;
        var otherBasketItem = otherBasketWithItem.Item;

        var expectedQuantity = BasketItem.MaxQuantity;

        // Act
        var result = mainBasket.MergeFrom(otherBasket);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Same(mainBasketItem, Assert.Single(mainBasket.Items));

        var item = mainBasket.Items.Single(i => i.ProductId == otherBasketItem.ProductId);

        Assert.Equal(itemProductId, item.ProductId);
        Assert.Equal(itemProductName, item.ProductName);
        Assert.Equal(itemProductPictureUrl, item.PictureUrl);
        Assert.Equal(expectedQuantity, item.Quantity);
    }

    [Fact]
    public void MergeFrom_WithNewItem_ReturnsSuccessAndAddsACloneToMainBasket()
    {
        // Arrange
        var mainBasketBuyerId = Guid.NewGuid();
        var mainBasketItemProductId = Guid.NewGuid();
        var mainBasketItemProductName = "Shoes";
        var mainBasketItemProductPictureUrl = "https://www.picture.com";
        var mainBasketItemInitialQuantity = 2;

        var mainBasketWithItem = CreateBasketWithItem(
            buyerId: mainBasketBuyerId,
            itemProductId: mainBasketItemProductId,
            itemProductName: mainBasketItemProductName,
            itemProductPictureUrl: mainBasketItemProductPictureUrl,
            itemQuantity: mainBasketItemInitialQuantity);

        var mainBasket = mainBasketWithItem.Basket;
        var mainBasketItem = mainBasketWithItem.Item;

        var otherBasketBuyerId = Guid.NewGuid();
        var otherBasketItemProductId = Guid.NewGuid();
        var otherBasketItemProductName = "T-Shirt";
        var otherBasketItemProductPictureUrl = "https://www.picture.com/2";
        var otherBasketItemInitialQuantity = 7;

        var otherBasketWithItem = CreateBasketWithItem(
            buyerId: otherBasketBuyerId,
            itemProductId: otherBasketItemProductId,
            itemProductName: otherBasketItemProductName,
            itemProductPictureUrl: otherBasketItemProductPictureUrl,
            itemQuantity: otherBasketItemInitialQuantity);

        var otherBasket = otherBasketWithItem.Basket;
        var otherBasketItem = otherBasketWithItem.Item;

        // Act
        var result = mainBasket.MergeFrom(otherBasket);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(mainBasketBuyerId, mainBasket.BuyerId);
        Assert.Equal(2, mainBasket.Items.Count);

        var actualMainBasketItem = mainBasket.Items.Single(i => i.ProductId == mainBasketItemProductId);
        var actualOtherBasketItem = mainBasket.Items.Single(i => i.ProductId == otherBasketItemProductId);

        Assert.Same(mainBasketItem, actualMainBasketItem);
        Assert.NotSame(otherBasketItem, actualOtherBasketItem);

        Assert.Equal(mainBasketItemProductId, actualMainBasketItem.ProductId);
        Assert.Equal(mainBasketItemProductName, actualMainBasketItem.ProductName);
        Assert.Equal(mainBasketItemProductPictureUrl, actualMainBasketItem.PictureUrl);
        Assert.Equal(mainBasketItemInitialQuantity, actualMainBasketItem.Quantity);

        Assert.Equal(otherBasketItemProductId, actualOtherBasketItem.ProductId);
        Assert.Equal(otherBasketItemProductName, actualOtherBasketItem.ProductName);
        Assert.Equal(otherBasketItemProductPictureUrl, actualOtherBasketItem.PictureUrl);
        Assert.Equal(otherBasketItemInitialQuantity, actualOtherBasketItem.Quantity);
    }

    [Fact]
    public void MergeFrom_WithExistingAndNewItems_UpdatesExistingItemAndAddsNewItemClone()
    {
        // Arrange
        var mainBasketBuyerId = Guid.NewGuid();
        var mainBasketItemProductId = Guid.NewGuid();
        var mainBasketItemProductName = "Shoes";
        var mainBasketItemProductPictureUrl = "https://www.picture.com";
        var mainBasketItemInitialQuantity = 2;

        var mainBasketWithItem = CreateBasketWithItem(
            buyerId: mainBasketBuyerId,
            itemProductId: mainBasketItemProductId,
            itemProductName: mainBasketItemProductName,
            itemProductPictureUrl: mainBasketItemProductPictureUrl,
            itemQuantity: mainBasketItemInitialQuantity);

        var mainBasket = mainBasketWithItem.Basket;
        var mainBasketItem = mainBasketWithItem.Item;

        var otherBasketBuyerId = Guid.NewGuid();
        var otherBasketItemProductId = Guid.NewGuid();
        var otherBasketItemProductName = "T-Shirt";
        var otherBasketItemProductPictureUrl = "https://www.picture.com/2";
        var otherBasketItemInitialQuantity = 7;

        var otherBasketWithItem = CreateBasketWithItem(
            buyerId: otherBasketBuyerId,
            itemProductId: otherBasketItemProductId,
            itemProductName: otherBasketItemProductName,
            itemProductPictureUrl: otherBasketItemProductPictureUrl,
            itemQuantity: otherBasketItemInitialQuantity);

        var otherBasket = otherBasketWithItem.Basket;
        var otherBasketItem = otherBasketWithItem.Item;

        var addItemResult = otherBasket.AddItem(
            mainBasketItemProductId,
            "Sweatpants",
            "https://www.picture.com/3",
            3);

        Assert.True(addItemResult.IsSuccess);

        var existingBasketItemNewQuantity = mainBasketItem.Quantity + 3;

        // Act
        var result = mainBasket.MergeFrom(otherBasket);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(mainBasketBuyerId, mainBasket.BuyerId);
        Assert.Equal(2, mainBasket.Items.Count);

        var actualMainBasketItem = mainBasket.Items.Single(i => i.ProductId == mainBasketItemProductId);
        var actualOtherBasketItem = mainBasket.Items.Single(i => i.ProductId == otherBasketItemProductId);

        Assert.Same(mainBasketItem, actualMainBasketItem);
        Assert.NotSame(otherBasketItem, actualOtherBasketItem);

        Assert.Equal(mainBasketItemProductId, actualMainBasketItem.ProductId);
        Assert.Equal(mainBasketItemProductName, actualMainBasketItem.ProductName);
        Assert.Equal(mainBasketItemProductPictureUrl, actualMainBasketItem.PictureUrl);
        Assert.Equal(existingBasketItemNewQuantity, actualMainBasketItem.Quantity);

        Assert.Equal(otherBasketItemProductId, actualOtherBasketItem.ProductId);
        Assert.Equal(otherBasketItemProductName, actualOtherBasketItem.ProductName);
        Assert.Equal(otherBasketItemProductPictureUrl, actualOtherBasketItem.PictureUrl);
        Assert.Equal(otherBasketItemInitialQuantity, actualOtherBasketItem.Quantity);
    }

    [Fact]
    public void GetItemQuantity_WithExistingProductId_ReturnsItemQuantity()
    {
        // Arrange
        var itemProductId = Guid.NewGuid();
        var itemQuantity = 4;

        var basketWithItem = CreateBasketWithItem(
            itemProductId: itemProductId,
            itemQuantity: itemQuantity);

        var basket = basketWithItem.Basket;

        // Act
        var quantity = basket.GetItemQuantity(itemProductId);

        // Assert
        Assert.Equal(itemQuantity, quantity);
    }

    [Fact]
    public void GetItemQuantity_WithNonExistentProductId_ReturnsZeroQuantity()
    {
        // Arrange
        var basketWithItem = CreateBasketWithItem(
            itemProductId: Guid.NewGuid(),
            itemQuantity: 4);

        var basket = basketWithItem.Basket;

        // Act
        var quantity = basket.GetItemQuantity(Guid.NewGuid());

        // Assert
        Assert.Equal(0, quantity);
    }

    [Fact]
    public void TotalItems_ReturnsSumOfBasketItemQuantities()
    {
        // Arrange
        var basketWithItem = CreateBasketWithItem(
            itemProductId: Guid.NewGuid(),
            itemQuantity: 4);

        var basket = basketWithItem.Basket;

        var addItemResult = basket.AddItem(
            Guid.NewGuid(),
            "T-Shirt",
            "https://www.picture.com/3",
            7);

        Assert.True(addItemResult.IsSuccess);

        var expectedTotalItems = 11;

        // Act
        var totalItems = basket.TotalItems;

        // Assert
        Assert.Equal(expectedTotalItems, totalItems);
    }
    private static (Basket Basket, BasketItem Item) CreateBasketWithItem(
        Guid? buyerId = null,
        Guid? itemProductId = null,
        string itemProductName = "Shoes",
        string itemProductPictureUrl = "https://www.pic.com",
        int itemQuantity = 1)
    {
        var basket = Basket.CreateEmpty(
            buyerId ?? Guid.NewGuid()).Value;

        var result = basket.AddItem(
            itemProductId ?? Guid.NewGuid(),
            itemProductName,
            itemProductPictureUrl,
            itemQuantity);

        Assert.True(result.IsSuccess);

        return (basket, Assert.Single(basket.Items));
    }


}