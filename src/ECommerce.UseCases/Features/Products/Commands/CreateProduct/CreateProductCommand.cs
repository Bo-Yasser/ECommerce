using ECommerce.Domain.Common;
using ECommerce.UseCases.Common.Models;
using MediatR;

namespace ECommerce.UseCases.Features.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(
    string Sku,
    string Name,
    string Description,
    decimal BasePriceUsd,
    Guid ProductTypeId,
    Guid ProductBrandId,
    Stream MainPictureContent,
    IReadOnlyList<CurrencyPriceInput>? PriceOverrides = null) : IRequest<Result<Guid>>;