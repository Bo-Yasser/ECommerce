namespace ECommerce.UseCases.Features.Products.Responses;
public sealed record AddProductImageResponse(
    ProductImageResponse Image,
    byte[] RowVersion);
