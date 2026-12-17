using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.StockAggregate;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Tests.TestData.Builders;

namespace ECommerce.Domain.Tests.Entities.StockAggregate;

public sealed class StockTests
{
    private static readonly Guid ReferenceId =
        Guid.Parse("a1b2c3d4-e5f6-4789-8123-456789abcdef");
    public static IEnumerable<TheoryDataRow<Guid?>> ValidReferenceIds =>
    [
        new(null),
        new(ReferenceId)
    ];

    public static IEnumerable<TheoryDataRow<int, Guid?>> ValidAdjustments =>
    [
        new(0, null),
        new(5, ReferenceId),
        new(20, null),
        new(20, ReferenceId)
    ];

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Deduct_WithInvalidAmount_ReturnsInvalidAmountFailure(int amount)
    {
        // Arrange
        var sut = new StockBuilder()
            .WithQuantity(10)
            .Build();

        var initialQuantity = sut.Quantity;
        var initialTransactionsCount = sut.Transactions.Count;

        // Act
        var result = sut.Deduct(amount, StockTransactionType.OrderDeduction);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockErrors.InvalidAmount, result.Error);

        Assert.Equal(initialQuantity, sut.Quantity);
        Assert.Equal(initialTransactionsCount, sut.Transactions.Count);
    }

    [Fact]
    public void Deduct_WithAmountGreaterThanAvailableQuantity_ReturnsInsufficientStockFailure()
    {
        // Arrange
        var sut = new StockBuilder()
            .WithQuantity(10)
            .Build();

        var initialQuantity = sut.Quantity;
        var initialTransactionsCount = sut.Transactions.Count;

        // Act
        var result = sut.Deduct(15, StockTransactionType.OrderDeduction);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockErrors.InsufficientStock, result.Error);

        Assert.Equal(initialQuantity, sut.Quantity);
        Assert.Equal(initialTransactionsCount, sut.Transactions.Count);
    }

    [Fact]
    public void Deduct_WithAmountEqualToAvailableQuantity_ReturnsSuccessAndSetsQuantityToZero()
    {
        // Arrange
        var sut = new StockBuilder()
            .WithQuantity(10)
            .Build();

        var initialTransactionsCount = sut.Transactions.Count;

        // Act
        var result = sut.Deduct(
            10,
            StockTransactionType.OrderDeduction,
            "Test Transaction",
            null);

        var expectedQuantityBefore = 10;
        var expectedQuantity = 0; // 10 - 10

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedQuantity, sut.Quantity);

        AssertTransactionCreated(
            sut,
            StockTransactionType.OrderDeduction,
            initialTransactionsCount,
            null,
            expectedQuantityBefore,
            expectedQuantity);
    }

    [Theory]
    [MemberData(nameof(ValidReferenceIds))]
    public void Deduct_WithAmountLessThanAvailableQuantity_ReturnsSuccessAndUpdatesQuantityAndAddsTransaction(Guid? referenceId)
    {
        // Arrange
        var sut = new StockBuilder()
            .WithQuantity(10)
            .Build();

        var initialTransactionsCount = sut.Transactions.Count;

        // Act
        var result = sut.Deduct(
            5,
            StockTransactionType.OrderDeduction,
            "Test Transaction",
            referenceId);

        var expectedQuantity = 5; // 10 - 5
        var expectedQuantityBefore = 10;

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedQuantity, sut.Quantity);

        AssertTransactionCreated(
            sut,
            StockTransactionType.OrderDeduction,
            initialTransactionsCount,
            referenceId,
            expectedQuantityBefore,
            expectedQuantity);
    }

    [Fact]
    public void Deduct_WithNotesExceedingMaxLength_ReturnsNotesLengthExceededFailure()
    {
        // Arrange
        var sut = new StockBuilder()
            .WithQuantity(10)
            .Build();

        var initialQuantity = sut.Quantity;
        var initialTransactionsCount = sut.Transactions.Count;

        // Act
        var result = sut.Deduct(
            5,
            StockTransactionType.OrderDeduction,
            new string('A', StockTransaction.MaxNotesLength + 1), // Notes exceeding max length
            null);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockTransactionErrors.NotesLengthExceeded, result.Error);

        Assert.Equal(initialQuantity, sut.Quantity);
        Assert.Equal(initialTransactionsCount, sut.Transactions.Count);
    }

    [Fact]
    public void Deduct_WithInvalidTransactionType_ReturnsInvalidTransactionTypeFailure()
    {
        // Arrange
        var sut = new StockBuilder()
            .WithQuantity(10)
            .Build();

        var initialQuantity = sut.Quantity;
        var initialTransactionsCount = sut.Transactions.Count;

        // Act
        var result = sut.Deduct(
            5,
            (StockTransactionType)999, // Invalid transaction type
            "Test Transaction",
            null);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockTransactionErrors.InvalidTransactionType, result.Error);

        Assert.Equal(initialQuantity, sut.Quantity);
        Assert.Equal(initialTransactionsCount, sut.Transactions.Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Restore_WithInvalidAmount_ReturnsInvalidAmountFailure(int amount)
    {
        // Arrange
        var sut = new StockBuilder()
            .WithQuantity(10)
            .Build();

        var initialQuantity = sut.Quantity;
        var initialTransactionsCount = sut.Transactions.Count;

        // Act
        var result = sut.Restore(amount, StockTransactionType.OrderReturn);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockErrors.InvalidAmount, result.Error);

        Assert.Equal(initialQuantity, sut.Quantity);
        Assert.Equal(initialTransactionsCount, sut.Transactions.Count);
    }

    [Theory]
    [MemberData(nameof(ValidReferenceIds))]
    public void Restore_WithValidAmount_ReturnsSuccessAndUpdatesQuantityAndAddsTransaction(Guid? referenceId)
    {
        // Arrange
        var sut = new StockBuilder()
            .WithQuantity(10)
            .Build();

        var initialTransactionsCount = sut.Transactions.Count;

        // Act
        var result = sut.Restore(
            5,
            StockTransactionType.OrderReturn,
            "Test Transaction",
            referenceId);

        var expectedQuantity = 15; // 10 + 5
        var expectedQuantityBefore = 10;

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedQuantity, sut.Quantity);

        AssertTransactionCreated(
            sut,
            StockTransactionType.OrderReturn,
            initialTransactionsCount,
            referenceId,
            expectedQuantityBefore,
            expectedQuantity);
    }

    [Fact]
    public void Restore_WithNotesExceedingMaxLength_ReturnsNotesLengthExceededFailure()
    {
        // Arrange
        var sut = new StockBuilder()
            .WithQuantity(10)
            .Build();

        var initialQuantity = sut.Quantity;
        var initialTransactionsCount = sut.Transactions.Count;

        // Act
        var result = sut.Restore(
            5,
            StockTransactionType.OrderReturn,
            new string('A', StockTransaction.MaxNotesLength + 1), // Notes exceeding max length
            null);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockTransactionErrors.NotesLengthExceeded, result.Error);

        Assert.Equal(initialQuantity, sut.Quantity);
        Assert.Equal(initialTransactionsCount, sut.Transactions.Count);
    }

    [Fact]
    public void Restore_WithInvalidTransactionType_ReturnsInvalidTransactionTypeFailure()
    {
        // Arrange
        var sut = new StockBuilder()
            .WithQuantity(10)
            .Build();

        var initialQuantity = sut.Quantity;
        var initialTransactionsCount = sut.Transactions.Count;

        // Act
        var result = sut.Restore(
            5,
            (StockTransactionType)999, // Invalid transaction type
            "Test Transaction",
            null);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockTransactionErrors.InvalidTransactionType, result.Error);

        Assert.Equal(initialQuantity, sut.Quantity);
        Assert.Equal(initialTransactionsCount, sut.Transactions.Count);
    }


    [Fact]
    public void AdjustQuantity_WithNegativeNewQuantity_ReturnsNegativeQuantityFailure()
    {
        // Arrange
        var sut = new StockBuilder()
            .WithQuantity(10)
            .Build();
        
        var initialQuantity = sut.Quantity;
        var initialTransactionsCount = sut.Transactions.Count;

        // Act
        var result = sut.AdjustQuantity(-5, "Test Transaction");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockErrors.NegativeQuantity, result.Error);

        Assert.Equal(initialQuantity, sut.Quantity);
        Assert.Equal(initialTransactionsCount, sut.Transactions.Count);
    }

    [Fact]
    public void AdjustQuantity_WithNewQuantityEqualToCurrentQuantity_ReturnsSuccessWithoutAddingNewTransaction()
    {
        // Arrange
        var sut = new StockBuilder()
            .WithQuantity(10)
            .Build();

        var initialQuantity = sut.Quantity;
        var initialTransactionsCount = sut.Transactions.Count;

        // Act
        var result = sut.AdjustQuantity(10, "Test Transaction");

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(initialQuantity, sut.Quantity);
        Assert.Equal(initialTransactionsCount, sut.Transactions.Count);
    }

    [Theory]
    [MemberData(nameof(ValidAdjustments))]
    public void AdjustQuantity_WithValidNewQuantity_ReturnsSuccessAndAddsTransaction(int newQuantity, Guid? referenceId)
    {
        // Arrange
        var sut = new StockBuilder()
            .WithQuantity(10)
            .Build();

        var initialTransactionsCount = sut.Transactions.Count;

        // Act
        var result = sut.AdjustQuantity(newQuantity, "Test Transaction", referenceId);
        
        var expectedQuantity = newQuantity;
        var expectedQuantityBefore = 10;

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedQuantity, sut.Quantity);

        AssertTransactionCreated(
            sut,
            StockTransactionType.ManualAdjustment,
            initialTransactionsCount,
            referenceId,
            expectedQuantityBefore,
            expectedQuantity);

    }

    [Fact]
    public void AdjustQuantity_WithNotesExceedingMaxLength_ReturnsNotesLengthExceededFailure()
    {
        // Arrange
        var sut = new StockBuilder()
            .WithQuantity(10)
            .Build();

        var initialQuantity = sut.Quantity;
        var initialTransactionsCount = sut.Transactions.Count;

        // Act
        var result = sut.AdjustQuantity(
            15,
            new string('A', StockTransaction.MaxNotesLength + 1), // Notes exceeding max length
            null);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockTransactionErrors.NotesLengthExceeded, result.Error);

        Assert.Equal(initialQuantity, sut.Quantity);
        Assert.Equal(initialTransactionsCount, sut.Transactions.Count);
    }

    private static void AssertTransactionCreated(
        Stock sut,
        StockTransactionType expectedType,
        int initialTransactionsCount,
        Guid? referenceId,
        int expectedQuantityBefore,
        int expectedQuantityAfter)

    {
        Assert.Equal(initialTransactionsCount + 1, sut.Transactions.Count);

        var transaction = sut.Transactions[^1];
        var expectedQuantityChanged = expectedQuantityAfter - expectedQuantityBefore;

        Assert.Equal(sut.Id, transaction.StockId);
        Assert.Equal(referenceId, transaction.ReferenceId);
        Assert.Equal("Test Transaction", transaction.Notes);
        Assert.Equal(expectedType, transaction.Type);

        Assert.Equal(expectedQuantityChanged, transaction.QuantityChanged);
        Assert.Equal(expectedQuantityBefore, transaction.QuantityBefore);
        Assert.Equal(expectedQuantityAfter, transaction.QuantityAfter);
    }
}
