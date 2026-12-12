namespace ECommerce.UseCases.Features.Products.Responses;

public sealed record ProductImageResponse(
    Guid Id,
    string Url,
    int DisplayOrder);
