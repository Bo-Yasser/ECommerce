using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;

namespace ECommerce.Domain.Entities.OrderAggregate;
public sealed class OrderDeliveryMethod
{
    public const int MaxNameLength = 100;
    public const int MaxEstimatedTimeLength = 100;

    private OrderDeliveryMethod() { }

    public string DeliveryMethodName { get; private set; } = null!;
    public decimal DeliveryMethodPrice { get; private set; }
    public string DeliveryMethodEstimatedTime { get; private set; } = null!;

    public static Result<OrderDeliveryMethod> Create(
        string deliveryMethodName,
        decimal deliveryMethodPrice,
        string deliveryMethodEstimatedTime)
    {

        var orderDeliveryMethod = new OrderDeliveryMethod();

        var nameResult = orderDeliveryMethod.SetDeliveryMethodName(deliveryMethodName);
        if (nameResult.IsFailure)
            return Result<OrderDeliveryMethod>.Failure(nameResult.Error!);

        var priceResult = orderDeliveryMethod.SetDeliveryMethodPrice(deliveryMethodPrice);
        if (priceResult.IsFailure)
            return Result<OrderDeliveryMethod>.Failure(priceResult.Error!);

        var timeResult = orderDeliveryMethod.SetDeliveryMethodEstimatedTime(deliveryMethodEstimatedTime);
        if (timeResult.IsFailure)
            return Result<OrderDeliveryMethod>.Failure(timeResult.Error!);

        return Result<OrderDeliveryMethod>.Success(orderDeliveryMethod);
    }

    private Result SetDeliveryMethodName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure(OrderErrors.OrderDeliveryMethodNameRequired);

        name = name.Trim();

        if (name.Length > MaxNameLength)
            return Result.Failure(OrderErrors.OrderDeliveryMethodNameLengthExceeded);

        DeliveryMethodName = name;
        return Result.Success();
    }

    private Result SetDeliveryMethodPrice(decimal price)
    {
        if (price < 0)
            return Result.Failure(OrderErrors.OrderDeliveryMethodNegativePrice);

        if (!MoneyRules.HasValidScale(price))
            return Result<decimal>.Failure(PricingErrors.InvalidAmountScale);

        DeliveryMethodPrice = price;
        return Result.Success();
    }

    private Result SetDeliveryMethodEstimatedTime(string estimatedTime)
    {
        if (string.IsNullOrWhiteSpace(estimatedTime))
            return Result.Failure(OrderErrors.OrderDeliveryMethodTimeRequired);

        estimatedTime = estimatedTime.Trim();

        if (estimatedTime.Length > MaxEstimatedTimeLength)
            return Result.Failure(OrderErrors.OrderDeliveryMethodTimeLengthExceeded);

        DeliveryMethodEstimatedTime = estimatedTime;
        return Result.Success();
    }

    public static Result<OrderDeliveryMethod> FromDeliveryMethod(
        DeliveryMethod deliveryMethod,
        decimal resolvedPrice)
    {
        if (deliveryMethod is null)
            return Result<OrderDeliveryMethod>.Failure(OrderErrors.OrderDeliveryMethodRequired);

        return Create(
            deliveryMethod.Name,
            resolvedPrice,
            deliveryMethod.EstimatedDeliveryTime);
    }
}