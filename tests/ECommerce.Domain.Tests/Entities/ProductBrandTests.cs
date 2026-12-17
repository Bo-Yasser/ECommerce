using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Tests.Entities;

public sealed class ProductBrandTests
{
    [Fact]
    public void Create_WithEmptyId_ReturnsInvalidIdFailure()
    {
        // Arrange
        var id = Guid.Empty;

        // Act
        var result = ProductBrand.Create(id, "Brand");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BrandErrors.InvalidId, result.Error);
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
        var result = ProductBrand.Create(id, name!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BrandErrors.NameRequired, result.Error);
    }

    [Fact]
    public void Create_WithNameExceedingMaxLength_ReturnsNameLengthExceededFailure()
    {
        // Arrange
        var id = Guid.NewGuid();
        var exceededName = new string('A', ProductBrand.MaxNameLength + 1);

        // Act
        var result = ProductBrand.Create(id, exceededName);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BrandErrors.NameLengthExceeded, result.Error);
    }

    [Fact]
    public void Create_WithNameExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var id = Guid.NewGuid();
        var nameBeforeTrimming = " " + new string('A', ProductBrand.MaxNameLength) + " ";
        var expectedName = new string('A', ProductBrand.MaxNameLength);

        // Act
        var result = ProductBrand.Create(id, nameBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedName, result.Value.Name);
    }

    [Fact]
    public void Create_WithValidParameters_ReturnsSuccess()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Brand";

        // Act
        var result = ProductBrand.Create(id, name);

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
        var brand = CreateSut();
        var originalName = brand.Name;

        // Act
        var result = brand.Update(name!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BrandErrors.NameRequired, result.Error);
        Assert.Equal(originalName, brand.Name);
    }

    [Fact]
    public void Update_WithNameExceedingMaxLength_ReturnsNameLengthExceededFailure()
    {
        // Arrange
        var brand = CreateSut();
        var originalName = brand.Name;

        var exceededName = new string('A', ProductBrand.MaxNameLength + 1);

        // Act
        var result = brand.Update(exceededName);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(BrandErrors.NameLengthExceeded, result.Error);
        Assert.Equal(originalName, brand.Name);
    }

    [Fact]
    public void Update_WithNameExceedingMaxLengthBeforeTrimming_ReturnsSuccessAndUpdatesName()
    {
        // Arrange
        var brand = CreateSut();
        var nameBeforeTrimming = " " + new string('A', ProductBrand.MaxNameLength) + " ";
        var expectedName = new string('A', ProductBrand.MaxNameLength);

        // Act
        var result = brand.Update(nameBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedName, brand.Name);
    }

    [Fact]
    public void Update_WithValidParameters_ReturnsSuccessAndUpdatesName()
    {
        // Arrange
        var brand = CreateSut();
        var newName = "Updated Brand";

        // Act
        var result = brand.Update(newName);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(newName, brand.Name);
    }
    private static ProductBrand CreateSut()
    {
        var result = ProductBrand.Create(Guid.NewGuid(), "Original Brand");

        Assert.True(result.IsSuccess);

        return result.Value;
    }
}
