namespace ECommerce.API.Contracts.Requests.Products;

public sealed record CreateProductRequest(
    string Sku,
    string Name,
    string Description,
    decimal BasePriceUsd,
    Guid ProductTypeId,
    Guid ProductBrandId,
    IFormFile? MainPicture,
    List<CreateProductPriceOverrideRequest>? PriceOverrides);

public sealed record CreateProductPriceOverrideRequest(
    string CurrencyCode,
    decimal Amount);