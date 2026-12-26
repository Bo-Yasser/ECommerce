using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;

namespace ECommerce.Domain.Entities;

public sealed class UserAddress : BaseEntity
{
    public const int MaxNameLength = 100;
    public const int MaxPhoneLength = 32;
    public const int MaxCountryLength = 100;
    public const int MaxCityLength = 100;
    public const int MaxStreetLength = 200;
    public const int MaxPostalCodeLength = 20;

    private UserAddress()
    {
    }

    public Guid UserId { get; private set; }
    public string RecipientFirstName { get; private set; } = null!;
    public string RecipientLastName { get; private set; } = null!;
    public string PhoneNumber { get; private set; } = null!;
    public string Country { get; private set; } = null!;
    public string City { get; private set; } = null!;
    public string Street { get; private set; } = null!;
    public string PostalCode { get; private set; } = null!;
    public bool IsDefault { get; private set; }

    public static Result<UserAddress> Create(
        Guid id,
        Guid userId,
        string recipientFirstName,
        string recipientLastName,
        string phoneNumber,
        string country,
        string city,
        string street,
        string postalCode,
        bool isDefault = false)
    {
        var idAndUserIdResult = ValidateIdAndUserId(userId, id);
        if (idAndUserIdResult.IsFailure)
            return Result<UserAddress>.Failure(idAndUserIdResult.Error!);

        var recipientNameResult = ValidateRecipientName(recipientFirstName, recipientLastName);
        if (recipientNameResult.IsFailure)
            return Result<UserAddress>.Failure(recipientNameResult.Error!);

        var phoneNumberResult = ValidatePhoneNumber(phoneNumber);
        if (phoneNumberResult.IsFailure)
            return Result<UserAddress>.Failure(phoneNumberResult.Error!);

        var locationResult = ValidateLocation(country, city, street, postalCode);
        if (locationResult.IsFailure)
            return Result<UserAddress>.Failure(locationResult.Error!);

        var userAddress = new UserAddress
        {
            Id = id,
            UserId = userId,
            RecipientFirstName = recipientNameResult.Value.FirstName,
            RecipientLastName = recipientNameResult.Value.LastName,
            PhoneNumber = phoneNumberResult.Value,
            Country = locationResult.Value.Country,
            City = locationResult.Value.City,
            Street = locationResult.Value.Street,
            PostalCode = locationResult.Value.PostalCode,
            IsDefault = isDefault
        };

        return Result<UserAddress>.Success(userAddress);
    }

    public Result Update(
        string recipientFirstName,
        string recipientLastName,
        string phoneNumber,
        string country,
        string city,
        string street,
        string postalCode,
        bool isDefault)
    {
        var recipientNameResult = ValidateRecipientName(recipientFirstName, recipientLastName);
        if (recipientNameResult.IsFailure)
            return Result.Failure(recipientNameResult.Error!);

        var phoneNumberResult = ValidatePhoneNumber(phoneNumber);
        if (phoneNumberResult.IsFailure)
            return Result.Failure(phoneNumberResult.Error!);

        var locationResult = ValidateLocation(country, city, street, postalCode);
        if (locationResult.IsFailure)
            return Result.Failure(locationResult.Error!);

        RecipientFirstName = recipientNameResult.Value.FirstName;
        RecipientLastName = recipientNameResult.Value.LastName;
        PhoneNumber = phoneNumberResult.Value;
        Country = locationResult.Value.Country;
        City = locationResult.Value.City;
        Street = locationResult.Value.Street;
        PostalCode = locationResult.Value.PostalCode;
        IsDefault = isDefault;

        return Result.Success();
    }

    private static Result ValidateIdAndUserId(Guid userId, Guid id)
    {
        if (id == Guid.Empty)
            return Result.Failure(UserAddressErrors.InvalidId);

        if (userId == Guid.Empty)
            return Result.Failure(UserAddressErrors.InvalidUserId);

        return Result.Success();
    }

    private static Result<(string FirstName, string LastName)> ValidateRecipientName(
        string firstName,
        string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName))
        {
            return Result<(string FirstName, string LastName)>
                .Failure(UserAddressErrors.InvalidName);
        }

        var trimmedFirstName = firstName.Trim();
        var trimmedLastName = lastName.Trim();

        if (trimmedFirstName.Length > MaxNameLength ||
            trimmedLastName.Length > MaxNameLength)
        {
            return Result<(string FirstName, string LastName)>
                .Failure(UserAddressErrors.InvalidName);
        }

        return Result<(string FirstName, string LastName)>.Success(
            (trimmedFirstName, trimmedLastName));
    }

    private static Result<string> ValidatePhoneNumber(string phoneNumber)
    {

        if (string.IsNullOrWhiteSpace(phoneNumber))
            return Result<string>.Failure(UserAddressErrors.InvalidPhoneNumber);

        phoneNumber = phoneNumber.Trim();

       if(phoneNumber.Length > MaxPhoneLength)
            return Result<string>.Failure(UserAddressErrors.InvalidPhoneNumber);

        return Result<string>.Success(phoneNumber);
    }

    private static Result<(string Country, string City, string Street, string PostalCode)> ValidateLocation(
        string country,
        string city,
        string street,
        string postalCode)
    {
        var trimmedCountry = country?.Trim();
        var trimmedCity = city?.Trim();
        var trimmedStreet = street?.Trim();
        var trimmedPostalCode = postalCode?.Trim();

        if (string.IsNullOrWhiteSpace(trimmedCountry) || trimmedCountry.Length > MaxCountryLength ||
            string.IsNullOrWhiteSpace(trimmedCity) || trimmedCity.Length > MaxCityLength ||
            string.IsNullOrWhiteSpace(trimmedStreet) || trimmedStreet.Length > MaxStreetLength)
        {
            return Result<(string Country, string City, string Street, string PostalCode)>
                .Failure(UserAddressErrors.InvalidLocation);
        }

        if (string.IsNullOrWhiteSpace(trimmedPostalCode) || trimmedPostalCode.Length > MaxPostalCodeLength)
        {
            return Result<(string Country, string City, string Street, string PostalCode)>
                .Failure(UserAddressErrors.InvalidPostalCode);
        }

        return Result<(string Country, string City, string Street, string PostalCode)>.Success(
            (trimmedCountry!, trimmedCity!, trimmedStreet!, trimmedPostalCode!));
    }

    public void RemoveDefaultStatus() => IsDefault = false;
    public void SetDefaultStatus() => IsDefault = true;
}
