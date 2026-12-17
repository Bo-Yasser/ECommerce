using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.StockAggregate;
using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Tests.Entities.StockAggregate;

public sealed class StockTransactionFactoryTests
{
    private static readonly Guid ReferenceId =
        Guid.Parse("a1b2c3d4-e5f6-4789-8123-456789abcdef");
    public static IEnumerable<TheoryDataRow<string?, Guid?>> ValidNotesAndReferenceIds =>
    [
        new(null, null),
        new("Test Reference", ReferenceId),
        new(null, ReferenceId),
        new("Test Reference", null)
    ];

    [Theory]
    [MemberData(nameof(ValidNotesAndReferenceIds))]
    public void Create_WithValidParametersAndPositiveQuantityChanged_ReturnsSuccessWithTransaction(string? notes, Guid? referenceId)
    {
        // Arrange
        var id = Guid.NewGuid();
        var stockId = Guid.NewGuid();
        var expectedQuantityBefore = 0;
        var expectedQuantityAfter = 10;
        var expectedQuantityChanged = 10;

        // Act
        var result = StockTransaction.Create(
            id: id,
            stockId: stockId,
            quantityChanged: expectedQuantityChanged,
            quantityBefore: expectedQuantityBefore,
            quantityAfter: expectedQuantityAfter,
            type: StockTransactionType.OrderReturn,
            referenceId: referenceId,
            notes: notes);

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(id, result.Value.Id);
        Assert.Equal(stockId, result.Value.StockId);
        Assert.Equal(referenceId, result.Value.ReferenceId);

        Assert.Equal(notes, result.Value.Notes);

        Assert.Equal(expectedQuantityBefore, result.Value.QuantityBefore);
        Assert.Equal(expectedQuantityAfter, result.Value.QuantityAfter);
        Assert.Equal(expectedQuantityChanged, result.Value.QuantityChanged);

        Assert.Equal(StockTransactionType.OrderReturn, result.Value.Type);
    }

    [Theory]
    [MemberData(nameof(ValidNotesAndReferenceIds))]
    public void Create_WithValidParametersAndNegativeQuantityChanged_ReturnsSuccessWithTransaction(string? notes, Guid? referenceId)
    {
        // Arrange
        var id = Guid.NewGuid();
        var stockId = Guid.NewGuid();
        var expectedQuantityBefore = 10;
        var expectedQuantityAfter = 0;
        var expectedQuantityChanged = -10;

        // Act
        var result = StockTransaction.Create(
            id: id,
            stockId: stockId,
            quantityChanged: expectedQuantityChanged,
            quantityBefore: expectedQuantityBefore,
            quantityAfter: expectedQuantityAfter,
            type: StockTransactionType.OrderDeduction,
            referenceId: referenceId,
            notes: notes);

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(id, result.Value.Id);
        Assert.Equal(stockId, result.Value.StockId);
        Assert.Equal(referenceId, result.Value.ReferenceId);

        Assert.Equal(notes, result.Value.Notes);

        Assert.Equal(expectedQuantityBefore, result.Value.QuantityBefore);
        Assert.Equal(expectedQuantityAfter, result.Value.QuantityAfter);
        Assert.Equal(expectedQuantityChanged, result.Value.QuantityChanged);

        Assert.Equal(StockTransactionType.OrderDeduction, result.Value.Type);
    }

    [Fact]
    public void Create_WithEmptyId_ReturnsInvalidIdFailure()
    {
        // Arrange
        var id = Guid.Empty;
        var stockId = Guid.NewGuid();

        // Act
        var result = StockTransaction.Create(
            id: id,
            stockId: stockId,
            quantityChanged: 10,
            quantityBefore: 0,
            quantityAfter: 10,
            type: StockTransactionType.OrderDeduction);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockTransactionErrors.InvalidId, result.Error);

    }

    [Fact]
    public void Create_WithEmptyStockId_ReturnsInvalidStockIdFailure()
    {
        // Arrange
        var id = Guid.NewGuid();
        var stockId = Guid.Empty;

        // Act
        var result = StockTransaction.Create(
            id: id,
            stockId: stockId,
            quantityChanged: 10,
            quantityBefore: 0,
            quantityAfter: 10,
            type: StockTransactionType.OrderDeduction);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockTransactionErrors.InvalidStockId, result.Error);
    }

    [Fact]
    public void Create_WithQuantityChangedEqualZero_ReturnsZeroQuantityChangedFailure()
    {
        // Arrange & Act
        var result = StockTransaction.Create(
            id: Guid.NewGuid(),
            stockId: Guid.NewGuid(),
            quantityChanged: 0,
            quantityBefore: 0,
            quantityAfter: 10,
            type: StockTransactionType.OrderDeduction);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockTransactionErrors.ZeroQuantityChanged, result.Error);
    }

    [Theory]
    [InlineData(-1, 10)]
    [InlineData(10, -1)]
    public void Create_WithNegativeQuantities_ReturnsNegativeQuantityStateFailure(int quantityBefore, int quantityAfter)
    {
        // Arrange & Act
        var result = StockTransaction.Create(
            id: Guid.NewGuid(),
            stockId: Guid.NewGuid(),
            quantityChanged: 10,
            quantityBefore: quantityBefore,
            quantityAfter: quantityAfter,
            type: StockTransactionType.OrderDeduction);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockTransactionErrors.NegativeQuantityState, result.Error);
    }

    [Fact]
    public void Create_WithQuantityBeforePlusQuantityChangedNotEqualQuantityAfter_ReturnsQuantityMismatchFailure()
    {
        // Arrange & Act
        var result = StockTransaction.Create(
            id: Guid.NewGuid(),
            stockId: Guid.NewGuid(),
            quantityChanged: 10,
            quantityBefore: 0,
            quantityAfter: 5,
            type: StockTransactionType.OrderDeduction);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockTransactionErrors.QuantityMismatch, result.Error);
    }

    [Theory]
    [InlineData("A", "A")]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData(" ", null)]
    [InlineData(" A ", "A")]
    public void Create_WithValidNotesLength_ReturnsSuccess(string? notes, string? expectedNotes)
    {
        // Arrange & Act
        var result = StockTransaction.Create(
            id: Guid.NewGuid(),
            stockId: Guid.NewGuid(),
            quantityChanged: 10,
            quantityBefore: 0,
            quantityAfter: 10,
            type: StockTransactionType.OrderDeduction,
            notes: notes);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedNotes, result.Value.Notes);
    }

    [Fact]
    public void Create_WithNotesEqualToMaxLength_ReturnsSuccess()
    {
        // Arrange
        var expectedNotes = new string('A', StockTransaction.MaxNotesLength);

        // Act
        var result = StockTransaction.Create(
            id: Guid.NewGuid(),
            stockId: Guid.NewGuid(),
            quantityChanged: 10,
            quantityBefore: 0,
            quantityAfter: 10,
            type: StockTransactionType.OrderDeduction,
            notes: expectedNotes);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedNotes, result.Value.Notes);
    }

    [Fact]
    public void Create_WithNotesExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var notes = new string('A', StockTransaction.MaxNotesLength) + " ";
        var expectedNotes = new string('A', StockTransaction.MaxNotesLength);

        // Act
        var result = StockTransaction.Create(
            id: Guid.NewGuid(),
            stockId: Guid.NewGuid(),
            quantityChanged: 10,
            quantityBefore: 0,
            quantityAfter: 10,
            type: StockTransactionType.OrderDeduction,
            notes: notes);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedNotes, result.Value.Notes);
    }

    [Fact]
    public void Create_WithNotesExceedingMaxLength_ReturnsNotesLengthExceededFailure()
    {
        // Arrange & Act
        var result = StockTransaction.Create(
            id: Guid.NewGuid(),
            stockId: Guid.NewGuid(),
            quantityChanged: 10,
            quantityBefore: 0,
            quantityAfter: 10,
            type: StockTransactionType.OrderDeduction,
            notes: new string('A', StockTransaction.MaxNotesLength + 1));

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockTransactionErrors.NotesLengthExceeded, result.Error);
    }

    [Fact]
    public void Create_WithInvalidTransactionType_ReturnsInvalidTransactionTypeFailure()
    {
        // Arrange & Act
        var result = StockTransaction.Create(
            id: Guid.NewGuid(),
            stockId: Guid.NewGuid(),
            quantityChanged: 10,
            quantityBefore: 0,
            quantityAfter: 10,
            type: (StockTransactionType)999);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StockTransactionErrors.InvalidTransactionType, result.Error);
    }
}
