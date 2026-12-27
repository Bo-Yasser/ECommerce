using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Tests.Entities.UserAddressAggregate;

public sealed class UserAddressTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Update_WithNullOrEmptyOrWhitespaceRecipientFirstName_ReturnsFirstNameRequiredFailure(string? firstName)
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        // Act
        var result = userAddress.UpdateUserAddress(recipientFirstName: firstName!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.FirstNameRequired, result.Error);
    }

    [Fact]
    public void Update_WithRecipientFirstNameExceedingMaxLength_ReturnsFirstNameLengthExceededFailure()
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        var recipientFirstName = new string('A', UserAddress.MaxNameLength + 1);

        // Act
        var result = userAddress.UpdateUserAddress(recipientFirstName: recipientFirstName);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.FirstNameLengthExceeded, result.Error);
    }

    [Fact]
    public void Update_WithRecipientFirstNameExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        var recipientFirstNameBeforeTrimming = " " + new string('A', UserAddress.MaxNameLength) + " ";
        var expectedRecipientFirstName = new string('A', UserAddress.MaxNameLength);

        // Act
        var result = userAddress.UpdateUserAddress(recipientFirstName: recipientFirstNameBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedRecipientFirstName, userAddress.RecipientFirstName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Update_WithNullOrEmptyOrWhitespaceRecipientLastName_ReturnsLastNameRequiredFailure(string? lastName)
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        // Act
        var result = userAddress.UpdateUserAddress(recipientLastName: lastName!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.LastNameRequired, result.Error);
    }

    [Fact]
    public void Update_WithRecipientLastNameExceedingMaxLength_ReturnsLastNameLengthExceededFailure()
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        var recipientLastName = new string('A', UserAddress.MaxNameLength + 1);

        // Act
        var result = userAddress.UpdateUserAddress(recipientLastName: recipientLastName);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.LastNameLengthExceeded, result.Error);
    }

    [Fact]
    public void Update_WithRecipientLastNameExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        var recipientLastNameBeforeTrimming = " " + new string('A', UserAddress.MaxNameLength) + " ";
        var expectedRecipientLastName = new string('A', UserAddress.MaxNameLength);

        // Act
        var result = userAddress.UpdateUserAddress(recipientLastName: recipientLastNameBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedRecipientLastName, userAddress.RecipientLastName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Update_WithNullOrEmptyOrWhitespacePhoneNumber_ReturnsPhoneNumberRequiredFailure(string? phoneNumber)
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        // Act
        var result = userAddress.UpdateUserAddress(phoneNumber: phoneNumber!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.PhoneNumberRequired, result.Error);
    }

    [Fact]
    public void Update_WithPhoneNumberExceedingMaxLength_ReturnsPhoneNumberLengthExceededFailure()
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        var phoneNumber = new string('1', UserAddress.MaxPhoneLength + 1);

        // Act
        var result = userAddress.UpdateUserAddress(phoneNumber: phoneNumber);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.PhoneNumberLengthExceeded, result.Error);
    }

    [Fact]
    public void Update_WithPhoneNumberExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        var phoneNumberBeforeTrimming = $" {new string('1', UserAddress.MaxPhoneLength)} ";
        var expectedPhoneNumber = new string('1', UserAddress.MaxPhoneLength);

        // Act
        var result = userAddress.UpdateUserAddress(phoneNumber: phoneNumberBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedPhoneNumber, userAddress.PhoneNumber);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Update_WithNullOrEmptyOrWhitespaceCountry_ReturnsCountryRequiredFailure(string? country)
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        // Act
        var result = userAddress.UpdateUserAddress(country: country!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.CountryRequired, result.Error);
    }

    [Fact]
    public void Update_WithCountryExceedingMaxLength_ReturnsCountryLengthExceededFailure()
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        var country = new string('A', UserAddress.MaxCountryLength + 1);

        // Act
        var result = userAddress.UpdateUserAddress(country: country);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.CountryLengthExceeded, result.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Update_WithNullOrEmptyOrWhitespaceCity_ReturnsCityRequiredFailure(string? city)
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        // Act
        var result = userAddress.UpdateUserAddress(city: city!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.CityRequired, result.Error);
    }

    [Fact]
    public void Update_WithCityExceedingMaxLength_ReturnsCityLengthExceededFailure()
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        var city = new string('A', UserAddress.MaxCityLength + 1);

        // Act
        var result = userAddress.UpdateUserAddress(city: city);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.CityLengthExceeded, result.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Update_WithNullOrEmptyOrWhitespaceStreet_ReturnsStreetRequiredFailure(string? street)
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        // Act
        var result = userAddress.UpdateUserAddress(street: street!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.StreetRequired, result.Error);
    }

    [Fact]
    public void Update_WithStreetExceedingMaxLength_ReturnsStreetLengthExceededFailure()
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        var street = new string('A', UserAddress.MaxStreetLength + 1);

        // Act
        var result = userAddress.UpdateUserAddress(street: street);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.StreetLengthExceeded, result.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Update_WithNullOrEmptyOrWhitespacePostalCode_ReturnsPostalCodeRequiredFailure(string? postalCode)
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        // Act
        var result = userAddress.UpdateUserAddress(postalCode: postalCode!);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.PostalCodeRequired, result.Error);
    }

    [Fact]
    public void Update_WithPostalCodeExceedingMaxLength_ReturnsPostalCodeLengthExceededFailure()
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        var postalCode = new string('1', UserAddress.MaxPostalCodeLength + 1);

        // Act
        var result = userAddress.UpdateUserAddress(postalCode: postalCode);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(UserAddressErrors.PostalCodeLengthExceeded, result.Error);
    }

    [Fact]
    public void Update_WithLocationFieldsExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        var countryBeforeTrimming = $" {new string('C', UserAddress.MaxCountryLength)} ";
        var cityBeforeTrimming = $" {new string('C', UserAddress.MaxCityLength)} ";
        var streetBeforeTrimming = $" {new string('S', UserAddress.MaxStreetLength)} ";
        var postalCodeBeforeTrimming = $" {new string('1', UserAddress.MaxPostalCodeLength)} ";

        var expectedCountry = new string('C', UserAddress.MaxCountryLength);
        var expectedCity = new string('C', UserAddress.MaxCityLength);
        var expectedStreet = new string('S', UserAddress.MaxStreetLength);
        var expectedPostalCode = new string('1', UserAddress.MaxPostalCodeLength);

        // Act
        var result = userAddress.UpdateUserAddress(
            country: countryBeforeTrimming,
            city: cityBeforeTrimming,
            street: streetBeforeTrimming,
            postalCode: postalCodeBeforeTrimming);

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(expectedCountry, userAddress.Country);
        Assert.Equal(expectedCity, userAddress.City);
        Assert.Equal(expectedStreet, userAddress.Street);
        Assert.Equal(expectedPostalCode, userAddress.PostalCode);
    }

    [Fact]
    public void Update_WithValidParameters_ReturnsSuccessAndUpdatesAllProperties()
    {
        // Arrange
        var userAddress = CreateValidUserAddress();

        var id = userAddress.Id;
        var userId = userAddress.UserId;

        var firstName = "John";
        var lastName = "Wick";
        var phoneNumber = "01112345678";
        var country = "United Kingdom";
        var city = "London";
        var street = "Baker Street";
        var postalCode = "SW1A 1AA";
        var isDefault = true;

        // Act
        var result = userAddress.Update(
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

    [Fact]
    public void SetDefaultStatus_SetsIsDefaultToTrue()
    {
        // Arrange
        var userAddress = CreateValidUserAddress(isDefault: false);

        // Act
        userAddress.SetDefaultStatus();

        // Assert
        Assert.True(userAddress.IsDefault);
    }

    [Fact]
    public void RemoveDefaultStatus_SetsIsDefaultToFalse()
    {
        // Arrange
        var userAddress = CreateValidUserAddress(isDefault:true);

        // Act
        userAddress.RemoveDefaultStatus();

        // Assert
        Assert.False(userAddress.IsDefault);
    }

    private static UserAddress CreateValidUserAddress(bool isDefault = false)
    {
        return UserAddress.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Mohamed",
            "Ahmed",
            "01004784353",
            "Egypt",
            "Giza",
            "Haram",
            "123456",
            isDefault).Value;
    }
}

public static class UserAddressTestExtensions
{
    public static Result UpdateUserAddress(
        this UserAddress userAddress,
        string recipientFirstName = "Mohamed",
        string recipientLastName = "Ahmed",
        string phoneNumber = "01004784353",
        string country = "Egypt",
        string city = "Giza",
        string street = "Haram",
        string postalCode = "123456",
        bool isDefault = false)
    {
        return userAddress.Update(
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