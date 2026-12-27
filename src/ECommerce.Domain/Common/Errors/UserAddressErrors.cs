using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Common.Errors;

public static class UserAddressErrors
{
    public static readonly Error NotFound =
        Error.NotFound(
            "UserAddress.NotFound",
            "Address was not found.");

    public static readonly Error InvalidId =
        Error.Validation(
            "UserAddress.InvalidId",
            "Address Id is required.");

    public static readonly Error InvalidUserId =
        Error.Validation(
            "UserAddress.InvalidUserId",
            "User Id is required.");

    public static readonly Error FirstNameRequired =
        Error.Validation(
            "UserAddress.FirstNameRequired",
            "Recipient first name is required");

    public static readonly Error FirstNameLengthExceeded =
        Error.Validation(
            "UserAddress.FirstNameLengthExceeded",
            $"First name cannot exceed {UserAddress.MaxNameLength} characters.");

    public static readonly Error LastNameRequired =
        Error.Validation(
            "UserAddress.LastNameRequired",
            "Recipient last name is required");

    public static readonly Error LastNameLengthExceeded =
        Error.Validation(
            "UserAddress.LastNameLengthExceeded",
            $"Last name cannot exceed {UserAddress.MaxNameLength} characters.");

    public static readonly Error PhoneNumberRequired =
        Error.Validation(
            "UserAddress.PhoneNumberRequired",
            "Phone number is required");

    public static readonly Error PhoneNumberLengthExceeded =
        Error.Validation(
            "UserAddress.PhoneNumberLengthExceeded",
            $"Phone number cannot exceed {UserAddress.MaxPhoneLength} characters.");

    public static readonly Error CountryRequired =
        Error.Validation(
            "UserAddress.CountryRequired",
            "Country is required.");

    public static readonly Error CountryLengthExceeded =
        Error.Validation(
            "UserAddress.CountryLengthExceeded",
            $"Country cannot exceed {UserAddress.MaxCountryLength} characters.");

    public static readonly Error CityRequired =
        Error.Validation(
            "UserAddress.CityRequired",
            "City is required.");

    public static readonly Error CityLengthExceeded =
        Error.Validation(
            "UserAddress.CityLengthExceeded",
            $"City cannot exceed {UserAddress.MaxCityLength} characters.");

    public static readonly Error StreetRequired =
        Error.Validation(
            "UserAddress.StreetRequired",
            "Street is required.");

    public static readonly Error StreetLengthExceeded =
        Error.Validation(
            "UserAddress.StreetLengthExceeded",
            $"Street cannot exceed {UserAddress.MaxStreetLength} characters.");

    public static readonly Error PostalCodeRequired =
        Error.Validation(
            "UserAddress.PostalCodeRequired",
            "Postal code is required.");

    public static readonly Error PostalCodeLengthExceeded =
        Error.Validation(
            "UserAddress.PostalCodeLengthExceeded",
            $"Postal code cannot exceed {UserAddress.MaxPostalCodeLength} characters.");

}
