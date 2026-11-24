namespace ECommerce.API.Contracts.Requests.Products;

public sealed record ReplaceMainPictureRequest(
    IFormFile? File,
    string RowVersion);