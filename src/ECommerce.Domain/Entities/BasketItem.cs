using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.ProductAggregate;
using System.Text.Json.Serialization;

namespace ECommerce.Domain.Entities;

public class BasketItem
{
    public const int MinQuantity = 1;
    public const int MaxQuantity = 99;


    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = null!;
    public string PictureUrl { get; private set; } = null!;
    public int Quantity { get; private set; }

    private BasketItem()
    {

    }

    [JsonConstructor]
    private BasketItem(Guid productId, string productName, string pictureUrl, int quantity)
    {
        ProductId = productId;
        ProductName = productName;
        PictureUrl = pictureUrl;
        Quantity = quantity;
    }

    public static Result<BasketItem> Create(
        Guid productId,
        string productName,
        string pictureUrl,
        int quantity)
    {
        if (productId == Guid.Empty) 
            return Result<BasketItem>.Failure(BasketErrors.InvalidProductId);

        var productNameResult = ValidateProductName(productName);
        if (productNameResult.IsFailure)
            return Result<BasketItem>.Failure(productNameResult.Error!);

        var pictureUrlResult = ValidatePictureUrl(pictureUrl);
        if (pictureUrlResult.IsFailure)
            return Result<BasketItem>.Failure(pictureUrlResult.Error!);

        var quantityResult = ValidateQuantity(quantity);
        if (quantityResult.IsFailure)
            return Result<BasketItem>.Failure(quantityResult.Error!);

        var basketItem = new BasketItem
        {
            ProductId = productId,
            ProductName = productNameResult.Value,
            PictureUrl = pictureUrlResult.Value,
            Quantity = quantityResult.Value
        };

        return Result<BasketItem>.Success(basketItem);
    }

    public Result Update(
        string productName,
        string pictureUrl,
        int quantity)
    {
        var quantityResult = ValidateQuantity(quantity);
        if (quantityResult.IsFailure)
            return Result.Failure(quantityResult.Error!);

        var productNameResult = ValidateProductName(productName);
        if (productNameResult.IsFailure)
            return Result.Failure(productNameResult.Error!);

        var pictureUrlResult = ValidatePictureUrl(pictureUrl);
        if (pictureUrlResult.IsFailure)
            return Result.Failure(pictureUrlResult.Error!);

        Quantity = quantityResult.Value;
        ProductName = productNameResult.Value;
        PictureUrl = pictureUrlResult.Value;

        return Result.Success();
    }

    public Result SetQuantity(int quantity)
    {
        var quantityResult = ValidateQuantity(quantity);
        if (quantityResult.IsFailure)
            return Result.Failure(quantityResult.Error!);

        Quantity = quantityResult.Value;
        return Result.Success();
    }

    public Result IncreaseQuantity(int amount)
    {
        if (amount <= 0)
            return Result.Failure(BasketErrors.InvalidQuantityIncrement);

        if (amount > MaxQuantity - Quantity) 
            return Result.Failure(BasketErrors.QuantityTooHigh);

        Quantity += amount;
        return Result.Success();
    }

    private static Result<string> ValidateProductName(string productName)
    {
        if (string.IsNullOrWhiteSpace(productName))
            return Result<string>.Failure(BasketErrors.InvalidProductName);

        var trimmed = productName.Trim();

        if (trimmed.Length > Product.MaxNameLength)
            return Result<string>.Failure(BasketErrors.InvalidProductName);

        return Result<string>.Success(trimmed);
    }

    private static Result<string> ValidatePictureUrl(string pictureUrl)
    {
        if (string.IsNullOrWhiteSpace(pictureUrl))
            return Result<string>.Failure(BasketErrors.InvalidPictureUrl);

        var trimmed = pictureUrl.Trim();

        if (trimmed.Length > Product.MaxMainPictureUrlLength)
            return Result<string>.Failure(BasketErrors.InvalidPictureUrl);

        return Result<string>.Success(trimmed);
    }

    private static Result<int> ValidateQuantity(int quantity)
    {
        if (quantity is < MinQuantity or > MaxQuantity)
            return Result<int>.Failure(BasketErrors.InvalidQuantity);

        return Result<int>.Success(quantity);
    }


}
