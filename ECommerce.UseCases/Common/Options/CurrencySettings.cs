namespace ECommerce.UseCases.Common.Options;

public sealed class CurrencySettings
{
    public const string SectionName = "Currencies";

    // The denomination used to maintain the product catalogue.
    public string BaseCurrency { get; set; } = "usd";

    // The currency used when the customer does not choose one.
    public string DefaultCurrency { get; set; } = "egp";

    // The currencies that customers are allowed to select at checkout.
    public string[] SupportedCurrencies { get; set; } = ["egp"];
}