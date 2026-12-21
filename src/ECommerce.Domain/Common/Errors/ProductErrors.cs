using ECommerce.Domain.Entities.ProductAggregate;

namespace ECommerce.Domain.Common.Errors;

public static class ProductErrors
{

    public static readonly Error NotFound =
        Error.NotFound("Product.NotFound", "Product Not Found");

    public static readonly Error InvalidId =
        Error.Validation("Product.InvalidId", "Product Id is invalid");

    public static readonly Error NameRequired = 
        Error.Validation("Product.NameRequired", "Product name is required");
    
    public static readonly Error DescriptionRequired = 
        Error.Validation("Product.DescriptionRequired", "Product Description is required");
    
    public static readonly Error ProductBrandRequired =
        Error.Validation("Product.ProductBrandRequired", "Product Brand is required");

    public static readonly Error ProductTypeRequired =
        Error.Validation("Product.ProductTypeRequired", "Product Type is required");

    public static readonly Error ProductBrandNotFound =
        Error.NotFound("Product.ProductBrandNotFound", "Product Brand not found");

    public static readonly Error ProductTypeNotFound =
        Error.NotFound("Product.ProductTypeNotFound", "Product Type not found");

    public static readonly Error NameLengthExceeded =
        Error.Validation("Product.NameLengthExceeded", $"Product Name Cannot Exceed {Product.MaxNameLength} characters.");

    public static readonly Error NameAlreadyExists =
        Error.Conflict("Product.NameAlreadyExists", "Product name already exists");

    public static readonly Error DescriptionLengthExceeded =
        Error.Validation("Product.DescriptionLengthExceeded", $"Product Description Cannot Exceed {Product.MaxDescriptionLength} characters.");

    public static readonly Error MainPictureUrlInvalid =
        Error.Validation("Product.MainPictureUrlInvalid", "Product main picture URL must be an absolute HTTP or HTTPS URL.");

    public static readonly Error MainPictureUrlRequired =
        Error.Validation("Product.MainPictureUrlRequired", "Product main picture URL is required");

    public static readonly Error MainPictureUrlLengthExceeded =
        Error.Validation("Product.MainPictureUrlLengthExceeded", $"Product main picture URL cannot exceed {Product.MaxMainPictureUrlLength} characters.");

    public static readonly Error MainPictureStorageKeyRequired =
        Error.Validation("Product.MainPictureStorageKeyRequired", "Product main picture storage key is required.");

    public static readonly Error MainPictureStorageKeyLengthExceeded =
        Error.Validation("Product.MainPictureStorageKeyLengthExceeded", $"Product main picture storage key cannot exceed {Product.MaxMainPictureStorageKeyLength} characters.");

    public static readonly Error SkuRequired =
        Error.Validation("Product.SkuRequired", "Product SKU is required");

    public static readonly Error SkuLengthExceeded =
        Error.Validation("Product.SkuLengthExceeded", $"Product SKU Cannot Exceed {Product.MaxSkuLength} characters.");

    public static readonly Error SkuInvalidFormat =
        Error.Validation("Product.SkuInvalidFormat", $"Invalid Product SKU format, it can only contain (Letters, Numbers, Dashes, Underscores).");

    public static readonly Error SkuAlreadyExists =
        Error.Conflict("Product.SkuAlreadyExists", "Product SKU already exists");

    public static readonly Error NegativePrice =
         Error.Validation("Product.NegativePrice", $"Product Price cannot be negative.");


    public static readonly Error CreateFailed = 
        Error.Failure("Product.CreateFailed", "Product could not be created");

    public static readonly Error UpdateFailed = 
        Error.Failure("Product.UpdateFailed", "Product could not be updated");

    public static readonly Error DeleteFailed =
        Error.Failure("Product.DeleteFailed", "Product could not be deleted");

    public static readonly Error ConcurrencyConflict =
        Error.Conflict("Product.ConcurrencyConflict", "Product was updated by another process. Please refresh and try again.");

    // ProductImage

    public static readonly Error ImageDisplayOrderInvalid =
        Error.Validation("Product.Image.ImageDisplayOrderInvalid", "Product image display order cannot be less than 1.");

    public static readonly Error ImageAlreadyExists =
        Error.Conflict("Product.Image.AlreadyExists", "This image has already been added to the product.");

    public static readonly Error ImageLimitReached =
        Error.Conflict("Product.Image.LimitReached", $"A product cannot have more than {Product.MaxGalleryImages} images.");

    public static readonly Error ImageNotFound =
        Error.NotFound("Product.Image.NotFound", "Product image not found");

    public static readonly Error ImageDisplayOrderOutOfRange =
        Error.Validation("Product.Image.DisplayOrderOutOfRange", "Product image display order must be between 1 and the current image count plus one.");

    public static readonly Error ImageInvalidId =
        Error.Validation("Product.Image.InvalidId", "Product image Id is invalid");

    public static readonly Error ImageUrlRequired =
        Error.Validation("Product.Image.UrlRequired", "Product image url is required");

    public static readonly Error ImageUrlLengthExceeded =
        Error.Validation("Product.Image.UrlLengthExceeded", $"Product image url cannot exceed {ProductImage.MaxUrlLength} characters.");

    public static readonly Error ImageUrlInvalid =
        Error.Validation("Product.Image.UrlInvalid", "Product image URL must be an absolute HTTP or HTTPS URL.");

    public static readonly Error ImageStorageKeyRequired =
        Error.Validation("Product.Image.StorageKeyRequired", "Product image storage key is required.");

    public static readonly Error ImageStorageKeyLengthExceeded =
        Error.Validation("Product.Image.StorageKeyLengthExceeded", $"Product image storage key cannot exceed {ProductImage.MaxStorageKeyLength} characters.");

    public static readonly Error ImageFileRequired =
        Error.Validation("Product.Image.FileRequired", "An image file is required.");

    public static readonly Error ImageFileTooLarge =
        Error.Validation("Product.Image.FileTooLarge", "Product image cannot exceed 5 MB.");

    public static readonly Error ImageFileFormatNotSupported =
        Error.Validation("Product.Image.FileFormatNotSupported", "Only JPEG, PNG, and WebP images are supported.");

    public static readonly Error ImageRowVersionRequired =
        Error.Validation("Product.Image.RowVersionRequired", "The current product row version is required.");

    public static readonly Error ImageFileInvalid =
        Error.Validation("Product.Image.FileInvalid", "The uploaded file is not a valid image.");

    public static readonly Error ImageAnimationNotSupported =
        Error.Validation("Product.Image.AnimationNotSupported", "Animated images are not supported.");

    public static readonly Error ImageDimensionsExceeded =
        Error.Validation("Product.Image.DimensionsExceeded", "Image dimensions exceed the allowed limits.");

    public static readonly Error ImageProcessingFailed =
        Error.Failure("Product.Image.ProcessingFailed", "The image could not be processed.");

}
