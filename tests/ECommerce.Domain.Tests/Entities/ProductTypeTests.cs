using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Tests.Entities;

public sealed class ProductTypeTests
{
    [Fact]
    public void Create_WithEmptyId_ReturnsInvalidIdFailure()
    {
        // Arrange
        var id = Guid.Empty;

        // Act
        var result = ProductType.Create(id, "Type");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(TypeErrors.InvalidId, result.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithEmptyOrWhitespaceOrNullName_ReturnsNameRequiredFailure(string? name)
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var result = ProductType.Create(id, name!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(TypeErrors.NameRequired, result.Error);
    }

    [Fact]
    public void Create_WithNameExceedingMaxLength_ReturnsNameLengthExceededFailure()
    {
        // Arrange
        var id = Guid.NewGuid();
        var exceededName = new string('A', ProductType.MaxNameLength + 1);

        // Act
        var result = ProductType.Create(id, exceededName);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(TypeErrors.NameLengthExceeded, result.Error);
    }

    [Fact]
    public void Create_WithNameExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var id = Guid.NewGuid();
        var nameBeforeTrimming = " " + new string('A', ProductType.MaxNameLength) + " ";
        var expectedName = new string('A', ProductType.MaxNameLength);

        // Act
        var result = ProductType.Create(id, nameBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedName, result.Value.Name);
    }

    [Fact]
    public void Create_WithValidParameters_ReturnsSuccess()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Type";

        // Act
        var result = ProductType.Create(id, name);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(id, result.Value.Id);
        Assert.Equal(name, result.Value.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Update_WithEmptyOrWhitespaceOrNullName_ReturnsNameRequiredFailure(string? name)
    {
        // Arrange
        var type = CreateSut();
        var originalName = type.Name;

        // Act
        var result = type.Update(name!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(TypeErrors.NameRequired, result.Error);
        Assert.Equal(originalName, type.Name);
    }

    [Fact]
    public void Update_WithNameExceedingMaxLength_ReturnsNameLengthExceededFailure()
    {
        // Arrange
        var type = CreateSut();
        var originalName = type.Name;

        var exceededName = new string('A', ProductType.MaxNameLength + 1);

        // Act
        var result = type.Update(exceededName);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(TypeErrors.NameLengthExceeded, result.Error);
        Assert.Equal(originalName, type.Name);
    }

    [Fact]
    public void Update_WithNameExceedingMaxLengthBeforeTrimming_ReturnsSuccessAndUpdatesName()
    {
        // Arrange
        var type = CreateSut();
        var nameBeforeTrimming = " " + new string('A', ProductType.MaxNameLength) + " ";
        var expectedName = new string('A', ProductType.MaxNameLength);

        // Act
        var result = type.Update(nameBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedName, type.Name);
    }

    [Fact]
    public void Update_WithValidParameters_ReturnsSuccessAndUpdatesName()
    {
        // Arrange
        var type = CreateSut();
        var newName = "Updated Type";

        // Act
        var result = type.Update(newName);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(newName, type.Name);
    }

    private static ProductType CreateSut()
    {
        var result = ProductType.Create(Guid.NewGuid(), "Original Type");

        Assert.True(result.IsSuccess);

        return result.Value;
    }
}