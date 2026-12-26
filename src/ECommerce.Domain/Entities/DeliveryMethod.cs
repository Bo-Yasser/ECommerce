using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.Pricing;

namespace ECommerce.Domain.Entities;

public sealed class DeliveryMethod : BaseEntity
{
    public const int MaxNameLength = 100;
    public const int MaxDescriptionLength = 500;
    public const int MaxDeliveryTimeLength = 100;
    public const int MaxDisplayOrderNumber = 100;

    private DeliveryMethod() { }

    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public decimal BasePriceUsd { get; private set; }

    private readonly List<CurrencyPriceOverride> _priceOverrides = [];
    public IReadOnlyList<CurrencyPriceOverride> PriceOverrides
        => _priceOverrides.AsReadOnly();

    public string EstimatedDeliveryTime { get; private set; } = null!;
    public bool IsAvailable { get; private set; }
    public int DisplayOrder { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public static Result<DeliveryMethod> Create(
        Guid id,
        string name,
        decimal basePrice,
        string estimatedDeliveryTime,
        string? description = null,
        bool isAvailable = true,
        int displayOrder = 0,
        IEnumerable<CurrencyPriceOverride>? priceOverrides = null)
    {
        if (id == Guid.Empty)
            return Result<DeliveryMethod>.Failure(DeliveryMethodErrors.InvalidId);

        var nameResult = ValidateName(name);
        if (nameResult.IsFailure)
            return Result<DeliveryMethod>.Failure(nameResult.Error!);

        var basePriceResult = ValidateBasePrice(basePrice);
        if (basePriceResult.IsFailure)
            return Result<DeliveryMethod>.Failure(basePriceResult.Error!);

        List<CurrencyPriceOverride>? requestedCopies = null;

        if (priceOverrides is not null)
        {
            var priceOverridesResult = PreparePriceOverrides(priceOverrides);
            if (priceOverridesResult.IsFailure)
                return Result<DeliveryMethod>.Failure(priceOverridesResult.Error!);

            requestedCopies = priceOverridesResult.Value!;
        }

        var estimatedDeliveryTimeResult = ValidateEstimatedDeliveryTime(estimatedDeliveryTime);
        if (estimatedDeliveryTimeResult.IsFailure)
            return Result<DeliveryMethod>.Failure(estimatedDeliveryTimeResult.Error!);

        var descriptionResult = ValidateDescription(description);
        if (descriptionResult.IsFailure)
            return Result<DeliveryMethod>.Failure(descriptionResult.Error!);

        var displayOrderResult = ValidateDisplayOrder(displayOrder);
        if (displayOrderResult.IsFailure)
            return Result<DeliveryMethod>.Failure(displayOrderResult.Error!);

        var deliveryMethod = new DeliveryMethod
        {
            Id = id,
            Name = nameResult.Value,
            BasePriceUsd = basePriceResult.Value,
            EstimatedDeliveryTime = estimatedDeliveryTimeResult.Value,
            Description = descriptionResult.Value,
            IsAvailable = isAvailable,
            DisplayOrder = displayOrder
        };

        if (requestedCopies is not null)
            deliveryMethod._priceOverrides.AddRange(requestedCopies);

        return Result<DeliveryMethod>.Success(deliveryMethod);
    }

    public Result Update(
        string name,
        decimal basePrice,
        string estimatedDeliveryTime,
        string? description = null,
        bool isAvailable = true,
        int displayOrder = 0,
        IEnumerable<CurrencyPriceOverride>? priceOverrides = null)
    {
        var nameResult = ValidateName(name);
        if (nameResult.IsFailure)
            return Result.Failure(nameResult.Error!);

        var basePriceResult = ValidateBasePrice(basePrice);
        if (basePriceResult.IsFailure)
            return Result.Failure(basePriceResult.Error!);

        List<CurrencyPriceOverride>? requestedCopies = null;

        if (priceOverrides is not null)
        {
            var priceOverridesResult = PreparePriceOverrides(priceOverrides);
            if (priceOverridesResult.IsFailure)
                return Result.Failure(priceOverridesResult.Error!);

            requestedCopies = priceOverridesResult.Value!;
        }

        var estimatedDeliveryTimeResult = ValidateEstimatedDeliveryTime(estimatedDeliveryTime);
        if (estimatedDeliveryTimeResult.IsFailure)
            return Result.Failure(estimatedDeliveryTimeResult.Error!);

        var descriptionResult = ValidateDescription(description);
        if (descriptionResult.IsFailure)
            return Result.Failure(descriptionResult.Error!);

        var displayOrderResult = ValidateDisplayOrder(displayOrder);
        if (displayOrderResult.IsFailure)
            return Result.Failure(displayOrderResult.Error!);

        Name = nameResult.Value;
        BasePriceUsd = basePriceResult.Value;
        EstimatedDeliveryTime = estimatedDeliveryTimeResult.Value;
        Description = descriptionResult.Value;
        IsAvailable = isAvailable;
        DisplayOrder = displayOrder;

        if (requestedCopies is not null)
            ApplyPriceOverrides(requestedCopies);

        TouchRelatedData();

        return Result.Success();
    }

    public decimal? GetExplicitPrice(string currencyCode)
    {
        var normalized = currencyCode.Trim().ToLowerInvariant();

        return _priceOverrides
            .FirstOrDefault(price =>
                price.CurrencyCode == normalized)
            ?.Amount;
    }

    private void TouchRelatedData() => UpdatedAt = DateTimeOffset.UtcNow;

    private static Result<List<CurrencyPriceOverride>> PreparePriceOverrides(IEnumerable<CurrencyPriceOverride> requestedPrices)
    {
        var requested = requestedPrices.ToList();

        var duplicateCurrencyExists = requested
            .GroupBy(price => price.CurrencyCode,
                StringComparer.OrdinalIgnoreCase)
            .Any(group => group.Count() > 1);

        if (duplicateCurrencyExists)
            return Result<List<CurrencyPriceOverride>>.Failure(PricingErrors.DuplicateCurrencyPrice);

        // Prepare independent instances before applying any changes.
        var requestedCopies = new List<CurrencyPriceOverride>(requested.Count);

        foreach (var requestedPrice in requested)
        {
            var copyResult = CurrencyPriceOverride.Create(
                requestedPrice.CurrencyCode,
                requestedPrice.Amount);

            if (copyResult.IsFailure)
                return Result<List<CurrencyPriceOverride>>.Failure(copyResult.Error!);

            requestedCopies.Add(copyResult.Value!);
        }

        return Result<List<CurrencyPriceOverride>>.Success(requestedCopies);
    }

    private void ApplyPriceOverrides(IReadOnlyList<CurrencyPriceOverride> requestedCopies)
    {
        // Remove omitted overrides and update existing amounts
        foreach (var existing in _priceOverrides.ToList())
        {
            var replacement = requestedCopies.FirstOrDefault(price =>
                price.CurrencyCode.Equals(
                    existing.CurrencyCode,
                    StringComparison.OrdinalIgnoreCase));

            if (replacement is null)
            {
                _priceOverrides.Remove(existing);
                continue;
            }

            _ = existing.UpdateAmount(replacement.Amount);
        }

        // Add new overrides
        foreach (var requestedPrice in requestedCopies)
        {
            var alreadyExists = _priceOverrides.Any(existing =>
                existing.CurrencyCode.Equals(
                    requestedPrice.CurrencyCode,
                    StringComparison.OrdinalIgnoreCase));

            if (!alreadyExists)
                _priceOverrides.Add(requestedPrice);
        }
    }

    private static Result<string> ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result<string>.Failure(DeliveryMethodErrors.NameRequired);

        name = name.Trim();

        if (name.Length > MaxNameLength)
            return Result<string>.Failure(DeliveryMethodErrors.NameLengthExceeded);

        return Result<string>.Success(name);
    }

    private static Result<decimal> ValidateBasePrice(decimal price)
    {
        if (price < 0)
            return Result<decimal>.Failure(DeliveryMethodErrors.NegativePrice);

        if (!MoneyRules.HasValidScale(price))
            return Result<decimal>.Failure(PricingErrors.InvalidAmountScale);

        return Result<decimal>.Success(price);
    }

    private static Result<string?> ValidateDescription(string? description)
    {
        if (description is null)
            return Result<string?>.Success(null);

        var trimmed = description.Trim();

        if (trimmed.Length > MaxDescriptionLength)
            return Result<string?>.Failure(DeliveryMethodErrors.DescriptionLengthExceeded);

        return Result<string?>.Success(trimmed);
    }

    private static Result<string> ValidateEstimatedDeliveryTime(string estimatedDeliveryTime)
    {

        if (string.IsNullOrWhiteSpace(estimatedDeliveryTime))
            return Result<string>.Failure(DeliveryMethodErrors.EstimatedDeliveryTimeRequired);

        estimatedDeliveryTime =  estimatedDeliveryTime.Trim();

        if (estimatedDeliveryTime.Length > MaxDeliveryTimeLength)
            return Result<string>.Failure(DeliveryMethodErrors.EstimatedDeliveryTimeLengthExceeded);

        return Result<string>.Success(estimatedDeliveryTime);
    }

    private static Result ValidateDisplayOrder(int displayOrder)
    {
        if (displayOrder < 0)
            return Result.Failure(DeliveryMethodErrors.NegativeDisplayOrder);

        if (displayOrder > MaxDisplayOrderNumber)
            return Result.Failure(DeliveryMethodErrors.DisplayOrderOutOfRange);


        return Result.Success();
    }

}
