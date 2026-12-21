using ECommerce.API.Constants;
using ECommerce.API.Contracts.Requests.Products;
using ECommerce.API.Contracts.Responses;
using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Constants;
using ECommerce.UseCases.Common.Images;
using ECommerce.UseCases.Common.Models;
using ECommerce.UseCases.Features.Products.Commands.AddProductImage;
using ECommerce.UseCases.Features.Products.Commands.CreateProduct;
using ECommerce.UseCases.Features.Products.Commands.DeleteProduct;
using ECommerce.UseCases.Features.Products.Commands.RemoveProductImage;
using ECommerce.UseCases.Features.Products.Commands.ReplaceMainPicture;
using ECommerce.UseCases.Features.Products.Commands.UpdateProduct;
using ECommerce.UseCases.Features.Products.Queries.GetPagedProducts;
using ECommerce.UseCases.Features.Products.Queries.GetProductById;
using ECommerce.UseCases.Features.Products.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

/// <summary>
/// API Controller responsible for managing the products catalog.
/// Provides endpoints for retrieving product as well as administrative operations (Create, Update, Delete).
/// </summary>
public class ProductsController(ISender sender) : ApiControllerBase
{
    /// <summary>
    /// Get a paginated list of all products
    /// </summary>
    /// <param name="query">A query used to specify product pagination and filtering</param>
    /// <param name="ct">A CancellationToken used to cancel the request</param>
    /// <returns>
    /// Returns a paginated list of products
    /// </returns>
    /// <response code="200">Products returned successfully</response>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ProductResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ProductResponse>>>> Paged(
        [FromQuery] GetPagedProductsQuery query,
        CancellationToken ct = default)
    {
        var result = await sender.Send(query, ct);
        if (result.IsFailure)
            return Problem(result);

        return FromPagedResult(result, query.PageNumber, query.PageSize, ProductMessages.ListRetrievedSuccessfully);
    }

    /// <summary>
    /// Gets a product by its Id
    /// </summary>
    /// <param name="id">The unique identifier of the product</param>
    /// <param name="currency">The optional three-letter supported currency code used to display the product price. If omitted, the store's configured default currency is used.</param>
    /// <param name="ct">A CancellationToken used to cancel the request</param>
    /// <returns>
    /// Returns the product details if found, otherwise returns a 404 Not Found response
    /// </returns>
    /// <response code="200">Product was found successfully</response>
    /// <response code="400">The currency code is invalid or is not supported by the store.</response>
    /// <response code="404">Product was not found</response>
    /// <response code="500">The exchange-rate service could not provide the required currency conversion rate.</response>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<ProductResponse>>> GetById(
        Guid id,
        [FromQuery] string? currency = null,
        CancellationToken ct = default)
    {
        var result = await sender.Send(
            new GetProductByIdQuery(id, currency),
            ct);
        if (result.IsFailure)
            return Problem(result);

        return Success(result.Value, ProductMessages.RetrievedSuccessfully);
    }

    /// <summary>
    /// Creates a new product
    /// </summary>
    /// <param name="request">The product details needed for creation</param>
    /// <param name="ct">A CancellationToken used to cancel the request</param>
    /// <returns>
    /// Returns the unique identifier of the newly created product
    /// </returns>
    /// <response code="201">Product created successfully</response>
    /// <response code="400">Invalid validation or bad request</response>
    /// <response code="401">Unauthorized user</response>
    /// <response code="403">Forbidden. User does not have the required role</response>
    /// <response code="404">The specified product brand or type was not found.</response>
    /// <response code="409">A product with the same name or SKU already exists.</response>
    /// <response code="500">The uploaded image could not be processed or an unexpected error occurred.</response>
    [HttpPost]
    [Authorize(Roles = $"{Roles.Admin},{Roles.SuperAdmin}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ImageUploadLimits.MaxRequestBodyBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = ImageUploadLimits.MaxFileSizeBytes)]
    [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<Guid>>> Create(
        [FromForm] CreateProductRequest request,
        CancellationToken ct = default)
    {
        var fileValidation = ValidateImageFile(request.MainPicture);

        if (fileValidation is not null)
            return fileValidation;

        await using var stream = request.MainPicture!.OpenReadStream();

        var priceOverrides = request.PriceOverrides?
            .Select(item => new CurrencyPriceInput(
                item.CurrencyCode,
                item.Amount))
            .ToArray();

        var command = new CreateProductCommand(
            request.Sku,
            request.Name,
            request.Description,
            request.BasePriceUsd,
            request.ProductTypeId,
            request.ProductBrandId,
            stream,
            priceOverrides);

        var result = await sender.Send(command, ct);

        if (result.IsFailure)
            return Problem(result);

        var response = ApiResponse<Guid>.Ok(
            result.Value,
            HttpContext.TraceIdentifier,
            ProductMessages.CreatedSuccessfully);

        return CreatedAtAction(
            actionName: nameof(GetById),
            routeValues: new { id = result.Value },
            value: response);
    }

    /// <summary>
    /// Updates an existing product by its Id
    /// </summary>
    /// <param name="id">The unique identifier of the product to update</param>
    /// <param name="request">The updated product details</param>
    /// <param name="ct">A CancellationToken used to cancel the request</param>
    /// <returns>
    /// Returns a success message if updated successfully
    /// </returns>
    /// <response code="200">Product updated successfully</response>
    /// <response code="400">Invalid validation or bad request</response>
    /// <response code="404">The product, specified brand, or product type was not found.</response>
    /// <response code="401">Unauthorized user</response>
    /// <response code="403">Forbidden. User does not have the required role</response>
    /// <response code="409">A conflict occurred, such as a duplicate product name or SKU, or a concurrency conflict.</response>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.SuperAdmin}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateProductRequest request,
        CancellationToken ct = default)
    {
        var command = new UpdateProductCommand(
            id,
            request.Sku,
            request.Name,
            request.Description,
            request.Price,
            request.ProductTypeId,
            request.ProductBrandId,
            request.RowVersion,
            request.PriceOverrides);

        var result = await sender.Send(command, ct);

        if (result.IsFailure)
            return Problem(result);

        return Success(ProductMessages.UpdatedSuccessfully);
    }

    /// <summary>
    /// Deletes a product by its Id
    /// </summary>
    /// <param name="id">The unique identifier of the product to delete</param>
    /// <param name="request">
    /// The request containing the expected row version of the product.
    /// </param>
    /// <param name="ct">A CancellationToken used to cancel the request</param>
    /// <returns>
    /// Returns a success message if deleted successfully
    /// </returns>
    /// <response code="200">Product deleted successfully</response>
    /// <response code="400">Invalid request</response>
    /// <response code="404">Product was not found</response>
    /// <response code="401">Unauthorized user</response>
    /// <response code="403">Forbidden. User does not have the required role</response>
    /// <response code="409">The product has been modified since the supplied row version was retrieved.</response>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.SuperAdmin}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(
        Guid id,
        [FromBody] DeleteProductRequest request,
        CancellationToken ct = default)
    {
        var result = await sender.Send(new DeleteProductCommand(id, request.RowVersion), ct);
        if (result.IsFailure)
            return Problem(result);

        return Success(ProductMessages.DeletedSuccessfully);
    }

    /// <summary>Replaces the main picture of an existing product.</summary>
    /// <param name="id">The unique identifier of the product whose main picture will be replaced.</param>
    /// <param name="request">The multipart form payload containing the new image file and the expected product row version encoded as a Base64 string.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the operation to complete.</param>
    /// <returns>An API response containing the updated main picture details and product row version.</returns>
    /// <response code="200">The main picture was replaced successfully.</response>
    /// <response code="400">The image file is missing or invalid, or the supplied product row version is missing or malformed.</response>
    /// <response code="401">The request does not contain a valid access token.</response>
    /// <response code="403">The authenticated user does not have the required Admin or SuperAdmin role.</response>
    /// <response code="404">The specified product was not found.</response>
    /// <response code="409">The product has been modified since the supplied row version was retrieved.</response>
    /// <response code="500">The uploaded image could not be processed or an unexpected error occurred.</response>
    [HttpPut("{id:guid}/main-picture")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.SuperAdmin}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ImageUploadLimits.MaxRequestBodyBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = ImageUploadLimits.MaxFileSizeBytes)]
    [ProducesResponseType(typeof(ApiResponse<ReplaceMainPictureResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<ReplaceMainPictureResponse>>> ReplaceMainPicture(
        Guid id,
        [FromForm] ReplaceMainPictureRequest request,
        CancellationToken ct = default)
    {
        var fileValidation = ValidateImageFile(request.File);

        if (fileValidation is not null)
            return fileValidation;

        if (!TryParseRowVersion(request.RowVersion, out var rowVersion))
            return Problem(Result.Failure(ProductErrors.ImageRowVersionRequired));

        await using var stream = request.File!.OpenReadStream();

        var command = new ReplaceMainPictureCommand(
            id,
            stream,
            rowVersion);

        var result = await sender.Send(command, ct);

        if (result.IsFailure)
            return Problem(result);

        return Success(result.Value, ProductMessages.MainPictureUpdatedSuccessfully);
    }

    /// <summary>Uploads an additional image to the product gallery. The main product picture is managed separately.</summary>
    /// <param name="id">The unique identifier of the product to which the image will be added.</param>
    /// <param name="request">The multipart form payload containing the image file, its display order, and the expected product row version encoded as a Base64 string.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the operation to complete.</param>
    /// <returns>An API response containing the uploaded image details and the updated product row version.</returns>
    /// <response code="200">The image was uploaded and added to the product gallery successfully.</response>
    /// <response code="400">The image file is missing or invalid, the display order is invalid, or the row version is missing or malformed.</response>
    /// <response code="401">The request does not contain a valid access token.</response>
    /// <response code="403">The authenticated user does not have the required Admin or SuperAdmin role.</response>
    /// <response code="404">The specified product was not found.</response>
    /// <response code="409">The product has been modified since the supplied row version was retrieved, the gallery image limit has been reached, or the image or display order already exists.</response>
    /// <response code="500">The uploaded image could not be processed or an unexpected error occurred.</response>
    [HttpPost("{id:guid}/images")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.SuperAdmin}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ImageUploadLimits.MaxRequestBodyBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = ImageUploadLimits.MaxFileSizeBytes)]
    [ProducesResponseType(typeof(ApiResponse<AddProductImageResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<AddProductImageResponse>>> AddImage(
        Guid id,
        [FromForm] AddProductImageRequest request,
        CancellationToken ct = default)
    {
        var fileValidation = ValidateImageFile(request.File);

        if (fileValidation is not null)
            return fileValidation;

        if (!TryParseRowVersion(request.RowVersion, out var rowVersion))
            return Problem(Result.Failure(ProductErrors.ImageRowVersionRequired));

        await using var stream = request.File!.OpenReadStream();

        var command = new AddProductImageCommand(
            id,
            stream,
            request.DisplayOrder,
            rowVersion);

        var result = await sender.Send(command, ct);

        if (result.IsFailure)
            return Problem(result);

        return Success(result.Value, ProductMessages.ImageAddedSuccessfully);
    }


    /// <summary>Removes an image from the product gallery and returns the updated product row version.</summary>
    /// <param name="id">The unique identifier of the product containing the image.</param>
    /// <param name="imageId">The unique identifier of the image to remove.</param>
    /// <param name="request">The payload containing the expected product row version encoded as a Base64 string.</param>
    /// <param name="ct">A cancellation token to observe while waiting for the operation to complete.</param>
    /// <returns>An API response containing the updated product row version.</returns>
    /// <response code="200">The image was removed successfully and the updated product row version was returned.</response>
    /// <response code="400">The supplied row version is missing or malformed.</response>
    /// <response code="401">The request does not contain a valid access token.</response>
    /// <response code="403">The authenticated user does not have the required Admin or SuperAdmin role.</response>
    /// <response code="404">The specified product or image was not found.</response>
    /// <response code="409">The product has been modified since the supplied row version was retrieved.</response>
    [HttpDelete("{id:guid}/images/{imageId:guid}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.SuperAdmin}")]
    [ProducesResponseType(typeof(ApiResponse<RemoveProductImageResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<RemoveProductImageResponse>>> RemoveImage(
        Guid id,
        Guid imageId,
        [FromBody] RemoveProductImageRequest request,
        CancellationToken ct = default)
    {
        if (!TryParseRowVersion(request.RowVersion, out var rowVersion))
            return Problem(Result.Failure(ProductErrors.ImageRowVersionRequired));

        var result = await sender.Send(
            new RemoveProductImageCommand(id, imageId, rowVersion),
            ct);

        if (result.IsFailure)
            return Problem(result);

        return Success(result.Value, ProductMessages.ImageRemovedSuccessfully);
    }

    private static bool TryParseRowVersion(string? encoded, out byte[] rowVersion)
    {
        rowVersion = [];

        if (string.IsNullOrWhiteSpace(encoded))
            return false;

        try
        {
            rowVersion = Convert.FromBase64String(encoded);
            return rowVersion.Length == 8;
        }
        catch (FormatException)
        {
            return false;
        }
    }
    private ActionResult? ValidateImageFile(IFormFile? file)
    {
        if (file is null || file.Length == 0)
            return Problem(Result.Failure(ProductErrors.ImageFileRequired));

        if (file.Length > ImageUploadLimits.MaxFileSizeBytes)
            return Problem(Result.Failure(ProductErrors.ImageFileTooLarge));

        return null;
    }
}