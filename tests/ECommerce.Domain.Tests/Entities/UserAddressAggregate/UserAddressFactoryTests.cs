using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Tests.Entities.UserAddressAggregate;

public sealed class UserAddressFactoryTests
{

    [Fact]
    public void Create_WithInvalidId_ReturnsInvalidIdFailure()
    {
        // Arrange & Act
        var result = CreateUserAddress(id: Guid.Empty);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.InvalidId, result.Error);
    }

    [Fact]
    public void Create_WithInvalidUserId_ReturnsInvalidUserIdFailure()
    {
        // Arrange & Act
        var result = CreateUserAddress(userId: Guid.Empty);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.InvalidUserId, result.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithNullOrEmptyOrWhitespaceRecipientFirstName_ReturnsFirstNameRequiredFailure(string? firstName)
    {
        // Arrange & Act
        var result = CreateUserAddress(recipientFirstName: firstName!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.FirstNameRequired, result.Error);
    }

    [Fact]
    public void Create_WithRecipientFirstNameExceedingMaxLength_ReturnsFirstNameLengthExceededFailure()
    {
        // Arrange
        var recipientFirstName = new string('A', UserAddress.MaxNameLength + 1);

        // Act
        var result = CreateUserAddress(recipientFirstName: recipientFirstName);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.FirstNameLengthExceeded, result.Error);
    }

    [Fact]
    public void Create_WithRecipientFirstNameExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var recipientFirstNameBeforeTrimming = " " + new string('A', UserAddress.MaxNameLength) + " ";
        var expectedRecipientFirstName = new string('A', UserAddress.MaxNameLength);

        // Act
        var result = CreateUserAddress(recipientFirstName: recipientFirstNameBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedRecipientFirstName, result.Value.RecipientFirstName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithNullOrEmptyOrWhitespaceRecipientLastName_ReturnsLastNameRequiredFailure(string? lastName)
    {
        // Arrange & Act
        var result = CreateUserAddress(recipientLastName: lastName!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.LastNameRequired, result.Error);
    }

    [Fact]
    public void Create_WithRecipientLastNameExceedingMaxLength_ReturnsLastNameLengthExceededFailure()
    {
        // Arrange
        var recipientLastName = new string('A', UserAddress.MaxNameLength + 1);

        // Act
        var result = CreateUserAddress(recipientLastName: recipientLastName);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.LastNameLengthExceeded, result.Error);
    }

    [Fact]
    public void Create_WithRecipientLastNameExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var recipientLastNameBeforeTrimming = " " + new string('A', UserAddress.MaxNameLength) + " ";
        var expectedRecipientLastName = new string('A', UserAddress.MaxNameLength);

        // Act
        var result = CreateUserAddress(recipientLastName: recipientLastNameBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedRecipientLastName, result.Value.RecipientLastName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithNullOrEmptyOrWhitespacePhoneNumber_ReturnsPhoneNumberRequiredFailure(string? phoneNumber)
    {
        // Arrange & Act
        var result = CreateUserAddress(phoneNumber: phoneNumber!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.PhoneNumberRequired, result.Error);
    }

    [Fact]
    public void Create_WithPhoneNumberExceedingMaxLength_ReturnsPhoneNumberLengthExceededFailure()
    {
        // Arrange
        var phoneNumber = new string('1', UserAddress.MaxPhoneLength + 1);

        // Act
        var result = CreateUserAddress(phoneNumber: phoneNumber);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.PhoneNumberLengthExceeded, result.Error);
    }

    [Fact]
    public void Create_WithPhoneNumberExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var phoneNumberBeforeTrimming = $" {new string('1', UserAddress.MaxPhoneLength)} ";
        var expectedPhoneNumber = new string('1', UserAddress.MaxPhoneLength);

        // Act
        var result = CreateUserAddress(phoneNumber: phoneNumberBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedPhoneNumber, result.Value.PhoneNumber);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithNullOrEmptyOrWhitespaceCountry_ReturnsCountryRequiredFailure(string? country)
    {
        // Arrange & Act
        var result = CreateUserAddress(country: country!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.CountryRequired, result.Error);
    }

    [Fact]
    public void Create_WithCountryExceedingMaxLength_ReturnsCountryLengthExceededFailure()
    {
        // Arrange
        var country = new string('A', UserAddress.MaxCountryLength + 1);

        // Act
        var result = CreateUserAddress(country: country);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.CountryLengthExceeded, result.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithNullOrEmptyOrWhitespaceCity_ReturnsCityRequiredFailure(string? city)
    {
        // Arrange & Act
        var result = CreateUserAddress(city: city!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.CityRequired, result.Error);
    }

    [Fact]
    public void Create_WithCityExceedingMaxLength_ReturnsCityLengthExceededFailure()
    {
        // Arrange
        var city = new string('A', UserAddress.MaxCityLength + 1);

        // Act
        var result = CreateUserAddress(city: city);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.CityLengthExceeded, result.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithNullOrEmptyOrWhitespaceStreet_ReturnsStreetRequiredFailure(string? street)
    {
        // Arrange & Act
        var result = CreateUserAddress(street: street!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.StreetRequired, result.Error);
    }

    [Fact]
    public void Create_WithStreetExceedingMaxLength_ReturnsStreetLengthExceededFailure()
    {
        // Arrange
        var street = new string('A', UserAddress.MaxStreetLength + 1);

        // Act
        var result = CreateUserAddress(street: street);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.StreetLengthExceeded, result.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithNullOrEmptyOrWhitespacePostalCode_ReturnsPostalCodeRequiredFailure(string? postalCode)
    {
        // Arrange & Act
        var result = CreateUserAddress(postalCode: postalCode!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.PostalCodeRequired, result.Error);
    }

    [Fact]
    public void Create_WithPostalCodeExceedingMaxLength_ReturnsPostalCodeLengthExceededFailure()
    {
        // Arrange
        var postalCode = new string('1', UserAddress.MaxPostalCodeLength + 1);

        // Act
        var result = CreateUserAddress(postalCode: postalCode);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.PostalCodeLengthExceeded, result.Error);
    }

    [Fact]
    public void Create_WithLocationFieldsExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var countryBeforeTrimming = $" {new string('C', UserAddress.MaxCountryLength)} ";
        var cityBeforeTrimming = $" {new string('C', UserAddress.MaxCityLength)} ";
        var streetBeforeTrimming = $" {new string('S', UserAddress.MaxStreetLength)} ";
        var postalCodeBeforeTrimming = $" {new string('1', UserAddress.MaxPostalCodeLength)} ";

        var expectedCountry = new string('C', UserAddress.MaxCountryLength);
        var expectedCity = new string('C', UserAddress.MaxCityLength);
        var expectedStreet = new string('S', UserAddress.MaxStreetLength);
        var expectedPostalCode = new string('1', UserAddress.MaxPostalCodeLength);

        // Act
        var result = CreateUserAddress(
            country: countryBeforeTrimming,
            city: cityBeforeTrimming,
            street: streetBeforeTrimming,
            postalCode: postalCodeBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(expectedCountry, result.Value.Country);
        Assert.Equal(expectedCity, result.Value.City);
        Assert.Equal(expectedStreet, result.Value.Street);
        Assert.Equal(expectedPostalCode, result.Value.PostalCode);
    }

    [Fact]
    public void Create_WithValidParameters_ReturnsSuccess()
    {
        // Arrange
        var id = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var firstName = "Mohamed";
        var lastName = "Ahmed";
        var phoneNumber = "01004784353";
        var country = "Egypt";
        var city = "Giza";
        var street = "Haram";
        var postalCode = "123456";
        var isDefault = true;

        // Act
        var result = UserAddress.Create(
            id,
            userId,
            firstName,
            lastName,
            phoneNumber,
            country,
            city,
            street,
            postalCode,
            isDefault);

        // Assert
        Assert.True(result.IsSuccess);

        var userAddress = result.Value;

        Assert.Equal(id, userAddress.Id);
        Assert.Equal(userId, userAddress.UserId);
        Assert.Equal(firstName, userAddress.RecipientFirstName);
        Assert.Equal(lastName, userAddress.RecipientLastName);
        Assert.Equal(phoneNumber, userAddress.PhoneNumber);
        Assert.Equal(country, userAddress.Country);
        Assert.Equal(city, userAddress.City);
        Assert.Equal(street, userAddress.Street);
        Assert.Equal(postalCode, userAddress.PostalCode);
        Assert.Equal(isDefault, userAddress.IsDefault);
    }

    private static Result<UserAddress> CreateUserAddress(
        Guid? id = null,
        Guid? userId = null,
        string recipientFirstName = "Mohamed",
        string recipientLastName = "Ahmed",
        string phoneNumber = "01004784353",
        string country = "Egypt",
        string city = "Giza",
        string street = "Haram",
        string postalCode = "123456",
        bool isDefault = false)
    {
        return UserAddress.Create(
            id ?? Guid.NewGuid(),
            userId ?? Guid.NewGuid(),
            recipientFirstName,
            recipientLastName,
            phoneNumber,
            country,
            city,
            street,
            postalCode,
            isDefault);
    }
}
