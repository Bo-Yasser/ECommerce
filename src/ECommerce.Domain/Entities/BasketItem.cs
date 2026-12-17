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

        var basketItem = new BasketItem() { ProductId = productId };

        var productNameResult = basketItem.SetProductName(productName);
        if(productNameResult.IsFailure) 
            return Result<BasketItem>.Failure(productNameResult.Error!);

        var pictureUrlResult = basketItem.SetPictureUrl(pictureUrl);
        if(pictureUrlResult.IsFailure)
            return Result<BasketItem>.Failure(pictureUrlResult.Error!);

        var quantityResult = basketItem.SetQuantity(quantity);
        if(quantityResult.IsFailure)
            return Result<BasketItem>.Failure(quantityResult.Error!);

        return Result<BasketItem>.Success(basketItem);
    }

    public Result Update(
        string productName,
        string pictureUrl,
        int quantity)
    {
        var quantityResult = SetQuantity(quantity);
        if (quantityResult.IsFailure)
            return quantityResult;

        var productNameResult = SetProductName(productName);
        if (productNameResult.IsFailure)
            return productNameResult;

        var pictureUrlResult = SetPictureUrl(pictureUrl);
        if (pictureUrlResult.IsFailure)
            return pictureUrlResult;


        return Result.Success();
    }

    private Result SetProductName(string productName)
    {
        if (string.IsNullOrWhiteSpace(productName)) 
            return Result.Failure(BasketErrors.InvalidProductName);

        productName = productName.Trim();
        if (productName.Length > Product.MaxNameLength) 
            return Result.Failure(BasketErrors.InvalidProductName);

        ProductName = productName;
        return Result.Success();
    }

    private Result SetPictureUrl(string pictureUrl)
    {
        if (string.IsNullOrWhiteSpace(pictureUrl)) 
            return Result.Failure(BasketErrors.InvalidPictureUrl);

        pictureUrl = pictureUrl.Trim();
        if (pictureUrl.Length > Product.MaxMainPictureUrlLength) 
            return Result.Failure(BasketErrors.InvalidPictureUrl);

        PictureUrl = pictureUrl;
        return Result.Success();
    }

    public Result SetQuantity(int quantity)
    {
        if (quantity is < MinQuantity or > MaxQuantity) 
            return Result.Failure(BasketErrors.InvalidQuantity);

        Quantity = quantity;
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

}
