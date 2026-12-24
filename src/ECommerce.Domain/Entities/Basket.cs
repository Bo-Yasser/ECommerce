using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using System.Text.Json.Serialization;

namespace ECommerce.Domain.Entities;

public class Basket
{
    public Guid BuyerId { get; private set; }

    private readonly List<BasketItem> _items = [];
    public IReadOnlyList<BasketItem> Items => _items.AsReadOnly();

    public int TotalItems => _items.Sum(item => item.Quantity);

    [JsonConstructor]
    private Basket(Guid buyerId, IReadOnlyList<BasketItem> items)
    {
        BuyerId = buyerId;
        _items = items.ToList();
    }

    public static Result<Basket> Create(
        Guid buyerId,
        List<BasketItem> items)
    {
        if (buyerId == Guid.Empty)
            return Result<Basket>.Failure(BasketErrors.InvalidBuyerId);

        return Result<Basket>.Success(new Basket(buyerId, items));
    }

    public static Result<Basket> CreateEmpty(Guid buyerId)
    {
        if (buyerId == Guid.Empty)
            return Result<Basket>.Failure(BasketErrors.InvalidBuyerId);

        return Result<Basket>.Success(new Basket(buyerId, []));
    }

    public Result AddItem(
        Guid productId,
        string productName,
        string pictureUrl,
        int quantity)
    {
        var existingItemResult = GetItem(productId);

        if (existingItemResult.IsSuccess)
        {
            var increaseQuantityResult = existingItemResult.Value.IncreaseQuantity(quantity);

            if (increaseQuantityResult.IsFailure)
                return Result.Failure(increaseQuantityResult.Error!);

            return Result.Success();
        }

        var createResult = BasketItem.Create(
            productId: productId,
            productName: productName,
            pictureUrl: pictureUrl,
            quantity: quantity);

        if (createResult.IsFailure)
            return Result.Failure(createResult.Error!);

        _items.Add(createResult.Value);
        return Result.Success();
    }
    public Result RemoveItem(Guid productId)
    {
        var existingItemResult = GetItem(productId);

        if (existingItemResult.IsFailure)
            return Result.Failure(existingItemResult.Error!);

        _items.Remove(existingItemResult.Value);
        return Result.Success();

    }
    public Result UpdateItemQuantity(Guid productId, int quantity)
    {
        var itemResult = GetItem(productId);
        if (itemResult.IsFailure)
            return Result.Failure(itemResult.Error!);

        return itemResult.Value.SetQuantity(quantity);
    }

    public Result MergeFrom(Basket other)
    {
        if (other.BuyerId == BuyerId)
            return Result.Failure(BasketErrors.CannotMergeSameBuyer);

        var quantityUpdates = new Dictionary<BasketItem, int>();
        var itemsToAdd = new List<BasketItem>();

        foreach (var item in other.Items)
        {
            var existingItem =
                _items.FirstOrDefault(existing => existing.ProductId == item.ProductId)
                ?? itemsToAdd.FirstOrDefault(existing => existing.ProductId == item.ProductId); // duplicated items if possible to exist, should get it and update it's quantity

            if (existingItem is null)
            {
                var createItemResult = BasketItem.Create(
                    item.ProductId,
                    item.ProductName,
                    item.PictureUrl,
                    item.Quantity);

                if (createItemResult.IsFailure)
                    return Result.Failure(createItemResult.Error!);

                itemsToAdd.Add(createItemResult.Value!);
                continue;
            }

            var currentQuantity = quantityUpdates.TryGetValue(existingItem, out var pendingQuantity)
                ? pendingQuantity
                : existingItem.Quantity;

            var mergedQuantity = Math.Min(
                currentQuantity + item.Quantity,
                BasketItem.MaxQuantity);

            quantityUpdates[existingItem] = mergedQuantity;
        }

        foreach (var (item, quantity) in quantityUpdates)
            item.SetQuantity(quantity);

        _items.AddRange(itemsToAdd);

        return Result.Success();
    }
    public void Clear() => _items.Clear();

    public int GetItemQuantity(Guid productId)
        => _items.FirstOrDefault(item => item.ProductId == productId)?.Quantity ?? 0;
    private Result<BasketItem> GetItem(Guid productId)
    {
        var item = _items.FirstOrDefault(item => item.ProductId == productId);
        if (item is null)
            return Result<BasketItem>.Failure(BasketErrors.ItemNotFound);

        return Result<BasketItem>.Success(item);
    }
}
