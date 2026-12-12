namespace ECommerce.API.Contracts.Requests.Products;

public sealed record AddProductImageRequest(
    IFormFile? File,
    int DisplayOrder,
    string RowVersion);