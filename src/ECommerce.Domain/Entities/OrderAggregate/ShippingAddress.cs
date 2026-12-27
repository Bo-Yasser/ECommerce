using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;

namespace ECommerce.Domain.Entities.OrderAggregate;

public sealed class ShippingAddress
{
    public const int MaxNameLength = 100;
    public const int MaxPhoneLength = 32;
    public const int MaxCountryLength = 100;
    public const int MaxCityLength = 100;
    public const int MaxStreetLength = 200;
    public const int MaxPostalCodeLength = 20;

    private ShippingAddress() { }

    public string RecipientFirstName { get; private set; } = null!;
    public string RecipientLastName { get; private set; } = null!;
    public string PhoneNumber { get; private set; } = null!;
    public string Country { get; private set; } = null!;
    public string City { get; private set; } = null!;
    public string Street { get; private set; } = null!;
    public string PostalCode { get; private set; } = null!;

    public static Result<ShippingAddress> Create(
        string firstName,
        string lastName,
        string phoneNumber,
        string country,
        string city,
        string street,
        string postalCode)
    {
        var address = new ShippingAddress();

        var firstNameResult = address.SetRecipientFirstName(firstName);
        if (firstNameResult.IsFailure) 
            return Result<ShippingAddress>.Failure(firstNameResult.Error!);

        var lastNameResult = address.SetRecipientLastName(lastName);
        if (lastNameResult.IsFailure) 
            return Result<ShippingAddress>.Failure(lastNameResult.Error!);

        var phoneResult = address.SetPhoneNumber(phoneNumber);
        if (phoneResult.IsFailure) 
            return Result<ShippingAddress>.Failure(phoneResult.Error!);

        var locationResult = address.SetLocation(country, city, street, postalCode);
        if (locationResult.IsFailure) 
            return Result<ShippingAddress>.Failure(locationResult.Error!);

        return Result<ShippingAddress>.Success(address);
    }

    private Result SetRecipientFirstName(string firstName)
    {
        if (string.IsNullOrWhiteSpace(firstName)) 
            return Result.Failure(OrderErrors.ShippingAddressFirstNameRequired);

        firstName = firstName.Trim();

        if (firstName.Length > MaxNameLength) 
            return Result.Failure(OrderErrors.ShippingAddressFirstNameLengthExceeded);

        RecipientFirstName = firstName;
        return Result.Success();
    }

    private Result SetRecipientLastName(string lastName)
    {
        if (string.IsNullOrWhiteSpace(lastName)) 
            return Result.Failure(OrderErrors.ShippingAddressLastNameRequired);

        lastName = lastName.Trim();

        if (lastName.Length > MaxNameLength) 
            return Result.Failure(OrderErrors.ShippingAddressLastNameLengthExceeded);

        RecipientLastName = lastName;
        return Result.Success();
    }

    private Result SetPhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber)) 
            return Result.Failure(OrderErrors.ShippingAddressPhoneNumberRequired);

        phoneNumber = phoneNumber.Trim();

        if (phoneNumber.Length > MaxPhoneLength) 
            return Result.Failure(OrderErrors.ShippingAddressPhoneNumberLengthExceeded);

        PhoneNumber = phoneNumber;
        return Result.Success();
    }

    private Result SetLocation(string country, string city, string street, string postalCode)
    {
        if (string.IsNullOrWhiteSpace(country))
            return Result.Failure(OrderErrors.ShippingAddressCountryRequired);

        country = country.Trim();

        if (country.Length > MaxCountryLength)
            return Result.Failure(OrderErrors.ShippingAddressCountryLengthExceeded);

        if (string.IsNullOrWhiteSpace(city))
            return Result.Failure(OrderErrors.ShippingAddressCityRequired);

        city = city.Trim();

        if (city.Length > MaxCityLength)
            return Result.Failure(OrderErrors.ShippingAddressCityLengthExceeded);

        if (string.IsNullOrWhiteSpace(street))
            return Result.Failure(OrderErrors.ShippingAddressStreetRequired);

        street = street.Trim();

        if (street.Length > MaxStreetLength)
            return Result.Failure(OrderErrors.ShippingAddressStreetLengthExceeded);

        if (string.IsNullOrWhiteSpace(postalCode))
            return Result.Failure(OrderErrors.ShippingAddressPostalCodeRequired);

        postalCode = postalCode.Trim();

        if (postalCode.Length > MaxPostalCodeLength)
            return Result.Failure(OrderErrors.ShippingAddressPostalCodeLengthExceeded);

        Country = country;
        City = city;
        Street = street;
        PostalCode = postalCode;

        return Result.Success();
    }

    public static Result<ShippingAddress> FromUserAddress(UserAddress address)
    {
        if (address is null)
            return Result<ShippingAddress>.Failure(OrderErrors.ShippingAddressRequired);

        return Create(
            address.RecipientFirstName,
            address.RecipientLastName,
            address.PhoneNumber,
            address.Country,
            address.City,
            address.Street,
            address.PostalCode);
    }

}
