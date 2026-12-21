using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.Pricing;

namespace ECommerce.Domain.Entities;

public sealed class DeliveryMethod : BaseEntity
{
    public const int MaxNameLength = 100;
    public const int MaxDescriptionLength = 500;
    public const int MaxDeliveryTimeLength = 100;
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
        if(id == Guid.Empty)
            return Result<DeliveryMethod>.Failure(DeliveryMethodErrors.InvalidId);
        var deliveryMethod = new DeliveryMethod() { Id = id };

        var nameResult = deliveryMethod.SetName(name);
        if(nameResult.IsFailure)
            return Result<DeliveryMethod>.Failure(nameResult.Error!);

        var basePriceResult = deliveryMethod.SetBasePrice(basePrice);
        if (basePriceResult.IsFailure)
            return Result<DeliveryMethod>.Failure(basePriceResult.Error!);

        var priceOverridesResult = deliveryMethod.InitializePriceOverrides(priceOverrides);
        if (priceOverridesResult.IsFailure)
            return Result<DeliveryMethod>.Failure(priceOverridesResult.Error!);

        var estimatedDeliveryTimeResult = deliveryMethod.SetEstimatedDeliveryTime(estimatedDeliveryTime);
        if (estimatedDeliveryTimeResult.IsFailure)
            return Result<DeliveryMethod>.Failure(estimatedDeliveryTimeResult.Error!);

        var descriptionResult = deliveryMethod.SetDescription(description);
        if (descriptionResult.IsFailure)
            return Result<DeliveryMethod>.Failure(descriptionResult.Error!);

        deliveryMethod.IsAvailable = isAvailable;
        deliveryMethod.DisplayOrder = displayOrder;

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
        var nameResult = SetName(name);
        if (nameResult.IsFailure)
            return nameResult;

        var basePriceResult = SetBasePrice(basePrice);
        if (basePriceResult.IsFailure)
            return basePriceResult;

        var priceOverridesResult = UpdatePriceOverrides(priceOverrides);
        if (priceOverridesResult.IsFailure)
            return priceOverridesResult;

        var estimatedDeliveryTimeResult = SetEstimatedDeliveryTime(estimatedDeliveryTime);
        if (estimatedDeliveryTimeResult.IsFailure)
            return estimatedDeliveryTimeResult;

        var descriptionResult = SetDescription(description);
        if (descriptionResult.IsFailure)
            return descriptionResult;

        IsAvailable = isAvailable;
        DisplayOrder = displayOrder;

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

    private Result InitializePriceOverrides(IEnumerable<CurrencyPriceOverride>? requestedPrices)
    {
        if (requestedPrices is null)
            return Result.Success();

        var requested = requestedPrices.ToList();

        var duplicateCurrencyExists = requested
            .GroupBy(price => price.CurrencyCode,
                StringComparer.OrdinalIgnoreCase)
            .Any(group => group.Count() > 1);

        if (duplicateCurrencyExists)
            return Result.Failure(PricingErrors.DuplicateCurrencyPrice);


        foreach (var requestedPrice in requested)
        {
            var currencyOverrideResult = CurrencyPriceOverride.Create(
                requestedPrice.CurrencyCode,
                requestedPrice.Amount);

            if (currencyOverrideResult.IsFailure)
                return Result.Failure(currencyOverrideResult.Error!);

            _priceOverrides.Add(currencyOverrideResult.Value);
        }
        return Result.Success();

    }
    private Result UpdatePriceOverrides(IEnumerable<CurrencyPriceOverride>? requestedPrices)
    {
        if (requestedPrices is null)
            return Result.Success();

        var requested = requestedPrices.ToList();

        var duplicateCurrencyExists = requested
            .GroupBy(price => price.CurrencyCode,
                StringComparer.OrdinalIgnoreCase)
            .Any(group => group.Count() > 1);

        if (duplicateCurrencyExists)
            return Result.Failure(PricingErrors.DuplicateCurrencyPrice);

        // Prepare independent instances before modifying the current collection.
        var requestedCopies = new List<CurrencyPriceOverride>(requested.Count);

        foreach (var requestedPrice in requested)
        {
            var copyResult = CurrencyPriceOverride.Create(
                requestedPrice.CurrencyCode,
                requestedPrice.Amount);

            if (copyResult.IsFailure)
                return Result.Failure(copyResult.Error!);

            requestedCopies.Add(copyResult.Value!);
        }

        // Remove Omitted Overrides, Update Existing Overrides Amount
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

            var updateResult = existing.UpdateAmount(replacement.Amount);

            if (updateResult.IsFailure)
                return Result.Failure(updateResult.Error!);
        }

        // Add New Overrides
        foreach (var requestedPrice in requestedCopies)
        {
            var alreadyExists = _priceOverrides.Any(existing =>
                existing.CurrencyCode.Equals(
                    requestedPrice.CurrencyCode,
                    StringComparison.OrdinalIgnoreCase));

            if (!alreadyExists)
                _priceOverrides.Add(requestedPrice);
        }

        return Result.Success();
    }
    private Result SetBasePrice(decimal price)
    {
        if (price < 0)
            return Result.Failure(DeliveryMethodErrors.NegativePrice);

        BasePriceUsd = price;
        return Result.Success();
    }
    private Result SetName(string name)
    {
        var trimmed = name.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
            return Result.Failure(DeliveryMethodErrors.NameRequired);

        if (trimmed.Length > MaxNameLength)
            return Result.Failure(DeliveryMethodErrors.NameLengthExceeded);

        Name = trimmed;
        return Result.Success();
    }

    private Result SetDescription(string? description)
    {
        if (description is null)
        {
            Description = null;
            return Result.Success();
        }

        var trimmed = description.Trim();
        if (trimmed.Length > MaxDescriptionLength)
            return Result.Failure(DeliveryMethodErrors.DescriptionLengthExceeded);

        Description = trimmed;
        return Result.Success();
    }

    private Result SetEstimatedDeliveryTime(string estimatedDeliveryTime)
    {
        var trimmed = estimatedDeliveryTime.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
            return Result.Failure(DeliveryMethodErrors.EstimatedDeliveryTimeRequired);

        if (trimmed.Length > MaxDeliveryTimeLength)
            return Result.Failure(DeliveryMethodErrors.EstimatedDeliveryTimeLengthExceeded);

        EstimatedDeliveryTime = trimmed;
        return Result.Success();
    }

    private void TouchRelatedData() => UpdatedAt = DateTimeOffset.UtcNow;

}