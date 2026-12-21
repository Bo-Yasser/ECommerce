using ECommerce.UseCases.Common.Models;

namespace ECommerce.API.Contracts.Requests.Products;

public sealed record UpdateProductRequest(
    string Sku,
    string Name,
    string Description,
    decimal Price,
    Guid ProductTypeId,
    Guid ProductBrandId,
    byte[] RowVersion,
    IReadOnlyList<CurrencyPriceInput>? PriceOverrides = null);

