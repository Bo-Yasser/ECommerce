using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.StockAggregate;
using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Tests.Entities.StockAggregate;

public sealed class StockFactoryTests
{
    private static readonly Guid ReferenceId =
        Guid.Parse("a1b2c3d4-e5f6-4789-8123-456789abcdef");
    public static IEnumerable<TheoryDataRow<Guid?>> ValidReferenceIds =>
    [
        new(null),
        new(ReferenceId)
    ];

    [Fact]
    public void Create_WithValidIds_ReturnsStockWithDefaultQuantity()
    {
        // Arrange
        var id = Guid.NewGuid();
        var productId = Guid.NewGuid();

        // Act
        var result = Stock.Create(id, productId);

        // Assert
        Assert.True(result.IsSuccess);

        var stock = result.Value!;
        Assert.Equal(id, stock.Id);
        Assert.Equal(productId, stock.ProductId);
        Assert.Equal(0, stock.Quantity);
        Assert.Empty(stock.Transactions);
    }

    [Theory]
    [MemberData(nameof(ValidReferenceIds))]
    public void Create_WithValidIdsAndExplicitValidQuantity_ReturnsStockWithSpecifiedQuantityAndInitialTransaction(Guid? referenceId)
    {
        // Arrange
        var id = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var initialQuantity = 50;

        // Act
        var result = Stock.Create(id, productId, initialQuantity, referenceId);

        // Assert
        Assert.True(result.IsSuccess);

        var stock = result.Value!;
        Assert.Equal(id, stock.Id);
        Assert.Equal(productId, stock.ProductId);
        Assert.Equal(initialQuantity, stock.Quantity);

        var transaction = Assert.Single(stock.Transactions);

        Assert.Equal(stock.Id, transaction.StockId);
        Assert.Equal(referenceId, transaction.ReferenceId);

        Assert.Equal(0, transaction.QuantityBefore);
        Assert.Equal(initialQuantity, transaction.QuantityChanged);
        Assert.Equal(initialQuantity, transaction.QuantityAfter);

        Assert.Equal(StockTransactionType.Initial, transaction.Type);
        Assert.Equal("Initial Stock Creation", transaction.Notes);
    }

    [Fact]
    public void Create_WithEmptyId_ReturnsInvalidIdFailure()
    {
        // Arrange
        var id = Guid.Empty;
        var productId = Guid.NewGuid();

        // Act
        var result = Stock.Create(id, productId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockErrors.InvalidId, result.Error);
    }

    [Fact]
    public void Create_WithEmptyProductId_ReturnsInvalidProductIdFailure()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var result = Stock.Create(id, Guid.Empty);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockErrors.InvalidProductId, result.Error);
    }

    [Fact]
    public void Create_WithNegativeQuantity_ReturnsNegativeQuantityFailure()
    {
        // Arrange
        var id = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var initialQuantity = -10;

        // Act
        var result = Stock.Create(id, productId, initialQuantity);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockErrors.NegativeQuantity, result.Error);

    }


}
