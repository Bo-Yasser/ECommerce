using ECommerce.UseCases.Common.Models;

namespace ECommerce.UseCases.Features.Products.Responses;

public sealed record ProductResponse(
    Guid Id,
    string Sku,
    string Name,
    string Description,
    decimal Price,
    string Currency,
    decimal BasePriceUsd,
    IReadOnlyList<CurrencyPriceOverrideResponse> PriceOverrides,
    string MainPictureUrl,
    string ProductType,
    string ProductBrand,
    byte[] RowVersion,
    int AvailableStock,
    bool InStock,
    IReadOnlyList<ProductImageResponse> Images);