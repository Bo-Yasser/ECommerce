using ECommerce.Domain.Common;
using ECommerce.UseCases.Common.Models;
using MediatR;

namespace ECommerce.UseCases.Features.Products.Commands.UpdateProduct;

public sealed record UpdateProductCommand(
    Guid Id,
    string Sku,
    string Name,
    string Description,
    decimal BasePriceUsd,
    Guid ProductTypeId,
    Guid ProductBrandId,
    byte[] RowVersion,
    IReadOnlyList<CurrencyPriceInput>? PriceOverrides = null) : IRequest<Result>;