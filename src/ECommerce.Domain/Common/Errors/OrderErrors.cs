namespace ECommerce.Domain.Common.Errors;

using ECommerce.Domain.Entities.OrderAggregate;

public static class OrderErrors
{
    // Order
    public static readonly Error NotFound =
        Error.NotFound("Order.NotFound", "Order not found");

    public static readonly Error InvalidId =
        Error.Validation("Order.InvalidId", "Order Id is invalid");

    public static readonly Error InvalidUserId =
        Error.Validation("Order.InvalidUserId", "User Id is invalid");

    public static readonly Error ShippingAddressRequired =
        Error.Validation("Order.ShippingAddressRequired", "Shipping address is required");

    public static readonly Error EmptyOrderItems =
        Error.Validation("Order.EmptyOrderItems", "An order must contain at least one item");

    public static readonly Error InvalidSubtotal =
         Error.Validation("Order.InvalidSubtotal", "Order subtotal cannot be negative");

    public static readonly Error AlreadyCanceled =
        Error.Conflict("Order.AlreadyCanceled", "Order is already canceled and cannot be modified");

    public static readonly Error AlreadyShipped =
        Error.Conflict("Order.AlreadyShipped", "Order has already been shipped and cannot be canceled or modified");

    public static readonly Error CannotCancel =
        Error.Conflict("Order.CannotCancel", "The order cannot be cancelled! only pending orders can be cancelled.");

    public static readonly Error OrderItemsLocked =
        Error.Conflict("Order.ItemsLocked", "Order items cannot be modified after payment preparation has started.");

    public static readonly Error InvalidStatusTransition =
        Error.Conflict("Order.InvalidStatusTransition", "Cannot transition to the requested order status");

    public static readonly Error CannotProcess = 
        Error.Conflict("Order.CannotProcess", "Only orders in 'Pending' status can be transitioned to 'Processing'.");

    public static readonly Error CannotDeliver =
        Error.Conflict("Order.CannotDeliver", "Only orders in 'Shipped' status can be transitioned to 'Delivered'.");
    
    public static readonly Error CannotShip =
        Error.Conflict("Order.CannotShip", "Only orders in 'Processing' status can be transitioned to 'Shipped'.");

    public static readonly Error OnlyCanEditPendingOrder =
        Error.Conflict("Order.OnlyCanEditPendingOrder", "Only orders in 'Pending' status can be edited.");

    public static readonly Error ConcurrencyConflict =
        Error.Conflict("Order.ConcurrencyConflict", "Order was updated by another process. Please refresh and try again.");

    public static readonly Error InvalidCurrency =
        Error.Validation("Order.InvalidCurrency", "Order currency is invalid.");

    public static readonly Error CurrencyLengthExceeded =
        Error.Validation("Order.CurrencyLengthExceeded", $"Order currency cannot exceed {Order.MaxCurrencyLength} characters.");

    public static readonly Error UnsupportedCurrency =
        Error.Validation("Order.UnsupportedCurrency", "The selected currency is not supported.");

    public static readonly Error CarrierRequired =
        Error.Validation("Order.Shipment.CarrierRequired", "The shipping carrier is required.");

    public static readonly Error CarrierLengthExceeded =
        Error.Validation("Order.Shipment.CarrierLengthExceeded", $"The shipping carrier cannot exceed {Order.MaxCarrierLength} characters.");

    public static readonly Error TrackingNumberRequired =
        Error.Validation("Order.Shipment.TrackingNumberRequired", "The tracking number is required.");

    public static readonly Error TrackingNumberLengthExceeded =
        Error.Validation("Order.Shipment.TrackingNumberLengthExceeded", $"The tracking number cannot exceed {Order.MaxTrackingNumberLength} characters.");

    public static readonly Error IdempotencyKeyLengthExceeded =
        Error.Validation("Order.IdempotencyKeyLengthExceeded", $"Idempotency Key cannot exceed {Order.MaxIdempotencyKeyLength} characters.");

    // OrderItem
    public static readonly Error OrderItemInvalidId =
        Error.Validation("Order.OrderItem.InvalidId", "Order Item Id is invalid");

    public static readonly Error ProductItemInvalidId =
        Error.Validation("Order.ProductItem.InvalidId", "Product Id in order item is invalid");

    public static readonly Error OrderItemNotFound =
        Error.NotFound("Order.OrderItem.OrderItemNotFound", "Order item not found");

    public static readonly Error OrderItemProductRequired =
        Error.Validation("Order.OrderItem.ProductRequired", "Product item details are required for the order item");

    public static readonly Error OrderItemInvalidQuantity =
         Error.Validation("Order.OrderItem.InvalidQuantity", "Order item quantity must be greater than zero");

    public static readonly Error OrderItemRequired =
        Error.Validation("Order.OrderItem.OrderItemRequired", "Order item is required");

    // ProductItemOrdered
    public static readonly Error ProductItemNameRequired =
        Error.Validation("Order.ProductItem.NameRequired", "Product name in order item is required");

    public static readonly Error ProductItemNameLengthExceeded =
        Error.Validation("Order.ProductItem.NameLengthExceeded", $"Product name in order item cannot exceed {ProductItemOrdered.MaxProductNameLength} characters.");

    public static readonly Error ProductItemPictureUrlRequired =
        Error.Validation("Order.ProductItem.PictureUrlRequired", "Product picture URL in order item is required.");

    public static readonly Error ProductItemPictureUrlLengthExceeded =
        Error.Validation("Order.ProductItem.PictureUrlLengthExceeded", $"Product picture URL in order item cannot exceed {ProductItemOrdered.MaxPictureUrlLength} characters.");

    public static readonly Error ProductItemPictureUrlInvalid =
        Error.Validation("Order.ProductItem.PictureUrlInvalid", "Product picture URL in order item must be an absolute HTTP or HTTPS URL.");

    public static readonly Error ProductItemNegativePrice =
         Error.Validation("Order.ProductItem.NegativePrice", "Product unit price in order item cannot be negative.");

    // OrderDeliveryMethod
    public static readonly Error OrderDeliveryMethodRequired =
        Error.Validation("Order.DeliveryMethod.Required", "Delivery Method is required");

    public static readonly Error OrderDeliveryMethodUnavailable =
        Error.Validation("Order.DeliveryMethod.Unavailable", "Delivery Method is unavailable");

    public static readonly Error OrderDeliveryMethodInvalidId =
        Error.Validation("Order.DeliveryMethod.InvalidId", "Delivery Method Id is invalid");

    public static readonly Error OrderDeliveryMethodNameRequired =
        Error.Validation("Order.DeliveryMethod.NameRequired", "Delivery method name is required");

    public static readonly Error OrderDeliveryMethodNameLengthExceeded =
        Error.Validation("Order.DeliveryMethod.NameLengthExceeded", $"Delivery method name cannot exceed {OrderDeliveryMethod.MaxNameLength} characters.");

    public static readonly Error OrderDeliveryMethodTimeRequired =
        Error.Validation("Order.DeliveryMethod.TimeRequired", "Delivery method estimated time is required");

    public static readonly Error OrderDeliveryMethodTimeLengthExceeded =
        Error.Validation("Order.DeliveryMethod.TimeLengthExceeded", $"Delivery method estimated time cannot exceed {OrderDeliveryMethod.MaxEstimatedTimeLength} characters.");

    public static readonly Error OrderDeliveryMethodNegativePrice =
         Error.Validation("Order.DeliveryMethod.NegativePrice", "Delivery method price cannot be negative.");

    // ShippingAddress
    public static readonly Error ShippingAddressFirstNameRequired =
        Error.Validation("Order.ShippingAddress.FirstNameRequired", "Recipient first name is required");

    public static readonly Error ShippingAddressFirstNameLengthExceeded =
        Error.Validation("Order.ShippingAddress.FirstNameLengthExceeded", $"First name cannot exceed {ShippingAddress.MaxNameLength} characters.");

    public static readonly Error ShippingAddressLastNameRequired =
        Error.Validation("Order.ShippingAddress.LastNameRequired", "Recipient last name is required");

    public static readonly Error ShippingAddressLastNameLengthExceeded =
        Error.Validation("Order.ShippingAddress.LastNameLengthExceeded", $"Last name cannot exceed {ShippingAddress.MaxNameLength} characters.");

    public static readonly Error ShippingAddressPhoneNumberRequired =
        Error.Validation("Order.ShippingAddress.PhoneNumberRequired", "Phone number is required");

    public static readonly Error ShippingAddressPhoneNumberLengthExceeded =
        Error.Validation("Order.ShippingAddress.PhoneNumberLengthExceeded", $"Phone number cannot exceed {ShippingAddress.MaxPhoneLength} characters.");

    public static readonly Error ShippingAddressCountryRequired =
        Error.Validation(
            "Order.ShippingAddress.CountryRequired",
            "Country is required.");

    public static readonly Error ShippingAddressCountryLengthExceeded =
        Error.Validation(
            "Order.ShippingAddress.CountryLengthExceeded",
            $"Country cannot exceed {ShippingAddress.MaxCountryLength} characters.");

    public static readonly Error ShippingAddressCityRequired =
        Error.Validation(
            "Order.ShippingAddress.CityRequired",
            "City is required.");

    public static readonly Error ShippingAddressCityLengthExceeded =
        Error.Validation(
            "Order.ShippingAddress.CityLengthExceeded",
            $"City cannot exceed {ShippingAddress.MaxCityLength} characters.");

    public static readonly Error ShippingAddressStreetRequired =
        Error.Validation(
            "Order.ShippingAddress.StreetRequired",
            "Street is required.");

    public static readonly Error ShippingAddressStreetLengthExceeded =
        Error.Validation(
            "Order.ShippingAddress.StreetLengthExceeded",
            $"Street cannot exceed {ShippingAddress.MaxStreetLength} characters.");

    public static readonly Error ShippingAddressPostalCodeRequired =
        Error.Validation(
            "Order.ShippingAddress.PostalCodeRequired",
            "Postal code is required.");

    public static readonly Error ShippingAddressPostalCodeLengthExceeded =
        Error.Validation(
            "Order.ShippingAddress.PostalCodeLengthExceeded",
            $"Postal code cannot exceed {ShippingAddress.MaxPostalCodeLength} characters.");

    public static readonly Error ShippingAddressNotOwned =
        Error.Validation("Order.ShippingAddress.NotOwned", "The shipping address does not belong to this user.");

    // Auth
    public static readonly Error TokenMissing =
        Error.UnAuthorized("Order.Auth.TokenMissing", "Authentication token is missing from the request.");

    // Basket
    public static readonly Error BasketNotFound =
        Error.NotFound("Order.Basket.BasketNotFound", "Basket was not found.");

    public static readonly Error BasketEmpty =
        Error.Validation("Order.Basket.BasketEmpty", "Basket is empty.");

    // Stock
    public static readonly Error StockNotFound =
        Error.NotFound("Order.Stock.StockNotFound", "Stock information for the specified product was not found.");

    // ExchangeRateSnapshot
    public static readonly Error ProviderRequired =
        Error.Validation("Order.OrderExchangeRateSnapshot.ProviderRequired", "Exchange rate provider is required.");

    public static readonly Error InvalidRateDate =
        Error.Validation("Order.OrderExchangeRateSnapshot.InvalidRateDate", "Exchange rate date is required.");

    public static readonly Error InvalidRate =
        Error.Validation("Order.OrderExchangeRateSnapshot.InvalidRate", "Exchange rate must be greater than zero.");

    public static readonly Error SameCurrencies =
        Error.Validation("Order.OrderExchangeRateSnapshot.SameCurrencies", "Base and quote currencies must be different.");

    public static readonly Error InvalidQuoteCurrency =
        Error.Validation("Order.OrderExchangeRateSnapshot.InvalidQuoteCurrency", "The quote currency code is invalid.");

    public static readonly Error InvalidBaseCurrency =
        Error.Validation("Order.OrderExchangeRateSnapshot.InvalidBaseCurrency", "The base currency code is invalid.");

    public static readonly Error ProviderTooLong = 
        Error.Validation("Order.OrderExchangeRateSnapshot.ProviderTooLong", "Exchange rate provider name is too long.");

    public static readonly Error ExchangeRateCurrencyMismatch =
        Error.Validation("Order.OrderExchangeRateSnapshot.ExchangeRateCurrencyMismatch", "The exchange rate quote currency must match the order currency.");
}