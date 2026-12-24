namespace ECommerce.Domain.Common.Errors;

public static class PricingErrors
{
    public static readonly Error InvalidCurrencyCode =
        Error.Validation(
            "Pricing.InvalidCurrencyCode",
            "The specified currency code is invalid.");

    public static readonly Error UnsupportedCurrency =
        Error.Validation(
            "Pricing.UnsupportedCurrency",
            "The selected currency is not supported by the store.");

    public static readonly Error ExchangeRateUnavailable =
        Error.Failure(
            "Pricing.ExchangeRateUnavailable",
            "The exchange rate is currently unavailable.");

    public static readonly Error InvalidExchangeRate =
        Error.Failure(
            "Pricing.InvalidExchangeRate",
            "The exchange rate provider returned an invalid rate.");

    public static readonly Error InvalidCurrencyPrice =
        Error.Validation(
            "Pricing.InvalidCurrencyPrice",
            "The currency price is invalid.");

    public static readonly Error DuplicateCurrencyPrice =
        Error.Validation(
            "Pricing.DuplicateCurrencyPrice",
            "A currency can have only one explicit price per item.");

    public static readonly Error InvalidAmountScale =
        Error.Validation(
            "Pricing.InvalidAmountScale",
            $"Price must not contain more than {MoneyRules.Scale} decimal places.");
}