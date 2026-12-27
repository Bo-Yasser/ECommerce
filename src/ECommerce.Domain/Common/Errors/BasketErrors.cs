using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Common.Errors;

public static class BasketErrors
{
    public static readonly Error BasketNotFound =
        Error.NotFound(
            "Basket.BasketNotFound",
            "Basket was not found.");

    public static readonly Error AuthenticatedBuyerIdMissing =
        Error.Validation(
            "Basket.AuthenticatedBuyerIdMissing",
            "The user id claim is missing or invalid in the authentication token.");

    public static readonly Error InvalidBuyerId =
        Error.Validation(
            "Basket.InvalidBuyerId",
            "A valid buyer id is required.");

    public static readonly Error InvalidProductId =
        Error.Validation(
            "Basket.InvalidProductId",
            "Product id is required.");

    public static readonly Error ProductNameRequired =
        Error.Validation(
            "Basket.ProductNameRequired",
            "Product name is required.");

    public static readonly Error ProductNameLengthExceeded =
        Error.Validation(
            "Basket.ProductNameLengthExceeded",
            $"Product name cannot exceed {BasketItem.MaxProductNameLength} characters.");

    public static readonly Error ProductPictureUrlRequired =
        Error.Validation(
            "Basket.ProductPictureUrlRequired",
            "Product picture url is required.");

    public static readonly Error ProductPictureUrlLengthExceeded =
        Error.Validation(
            "Basket.ProductPictureUrlLengthExceeded",
            $"Product picture URL cannot exceed {BasketItem.MaxProductPictureUrlLength} characters.");

    public static readonly Error ProductPictureUrlInvalid =
        Error.Validation(
            "Basket.ProductPictureUrlInvalid",
            "Product picture URL must be an absolute HTTP or HTTPS URL.");

    public static readonly Error InvalidUnitPrice =
        Error.Validation(
            "Basket.InvalidUnitPrice",
            "Unit price must be greater than zero.");

    public static readonly Error InvalidQuantity =
        Error.Validation(
            "Basket.InvalidQuantity",
            $"Quantity must be between {BasketItem.MinQuantity} and {BasketItem.MaxQuantity}.");

    public static readonly Error InvalidQuantityIncrement =
        Error.Validation(
            "Basket.InvalidQuantityIncrement",
            "Quantity increment must be greater than zero.");

    public static readonly Error QuantityTooHigh =
        Error.Validation(
            "Basket.QuantityTooHigh",
            $"Total quantity for a product cannot exceed {BasketItem.MaxQuantity}.");

    public static readonly Error ItemNotFound =
        Error.NotFound(
            "Basket.ItemNotFound",
            "The product was not found in the basket.");

    public static readonly Error ProductNotFound =
        Error.NotFound("Basket.ProductNotFound", "Product Not Found");

    public static readonly Error AnonymousBasketNotFound =
        Error.NotFound(
            "Basket.AnonymousBasketNotFound",
            "The anonymous basket to merge was not found or is already empty.");

    public static readonly Error CannotMergeSameBuyer =
        Error.Validation(
            "Basket.CannotMergeSameBuyer",
            "Cannot merge a basket into itself.");

    public static readonly Error AnonymousBuyerRequired =
        Error.Validation(
            "Basket.AnonymousBuyerRequired",
            "Anonymous buyer id is required.");

    public static readonly Error OutOfStock =
        Error.Validation("Basket.Stock.OutOfStock", "Product is out of stock.");

    public static readonly Error InsufficientStock =
        Error.Validation("Basket.Stock.InsufficientStock", "Insufficient stock quantity available.");
}
