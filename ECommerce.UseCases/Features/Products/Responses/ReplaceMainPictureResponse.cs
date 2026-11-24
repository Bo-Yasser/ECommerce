namespace ECommerce.UseCases.Features.Products.Responses;

public sealed record ReplaceMainPictureResponse(
    string MainPictureUrl,
    byte[] RowVersion);
