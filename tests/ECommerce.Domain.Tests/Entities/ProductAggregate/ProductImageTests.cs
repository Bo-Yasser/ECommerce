using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.ProductAggregate;
using ECommerce.Domain.Tests.TestData.Builders;

namespace ECommerce.Domain.Tests.Entities.ProductAggregate;

public sealed class ProductImageTests
{
    private const string TestPictureUrl = "https://www.picture.com";
    private static readonly Guid ImageId = Guid.Parse("a1b2c3d4-e5f6-4789-8123-456789abcdef");
    public static IEnumerable<TheoryDataRow<Guid>> MissingImageIds =>
    [
        Guid.Empty,
        new(ImageId)
    ];

    [Fact]
    public void AddImage_WithDisplayOrderLessThanOne_ReturnsImageDisplayOrderInvalidFailure()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        // Act
        var result = product.AddImage(
            Guid.NewGuid(),
            TestPictureUrl,
            "KEY",
            0);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ImageDisplayOrderInvalid, result.Error);

        Assert.Empty(product.Images);
    }


    [Fact]
    public void AddImage_WhenMaxGalleryImagesLimitIsReached_ReturnsImageLimitReachedFailure()
    {
        // Arrange
        List<ProductImageData> imagesData = CreateImagesDataCollection(10);

        var product = new ProductBuilder()
            .WithImages(imagesData)
            .Build();

        var expectedGalleryCount = 10;

        // Act
        var result = product.AddImage(
            Guid.NewGuid(),
            TestPictureUrl,
            "KEY",
            11);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ImageLimitReached, result.Error);

        Assert.Equal(expectedGalleryCount, product.Images.Count);
    }

    [Fact]
    public void AddImage_WithDisplayOrderExceedingAllowedRange_ReturnsImageDisplayOrderOutOfRangeFailure()
    {
        // Arrange
        var imagesData = CreateImagesDataCollection(1);

        var product = new ProductBuilder()
            .WithImages(imagesData)
            .Build();

        var expectedGalleryCount = 1;

        // Act
        var result = product.AddImage(
            Guid.NewGuid(),
            TestPictureUrl,
            "KEY",
            3);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ImageDisplayOrderOutOfRange, result.Error);

        Assert.Equal(expectedGalleryCount, product.Images.Count);
    }

    [Fact]
    public void AddImage_WithInvalidImageId_ReturnsImageInvalidIdFailure()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        // Act
        var result = product.AddImage(
            Guid.Empty,
            TestPictureUrl,
            "KEY",
            1);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ImageInvalidId, result.Error);

        Assert.Empty(product.Images);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void AddImage_WithNullOrEmptyOrWhitespaceUrl_ReturnsImageUrlRequiredFailure(string? url)
    {
        // Arrange
        var product = new ProductBuilder().Build();

        // Act
        var result = product.AddImage(
            Guid.NewGuid(),
            url!,
            "KEY",
            1);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ImageUrlRequired, result.Error);

        Assert.Empty(product.Images);
    }

    [Fact]
    public void AddImage_WithUrlExceedingMaxLength_ReturnsImageUrlLengthExceededFailure()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        // Act
        var url = 
            $"{TestPictureUrl}/{new string('A', ProductImage.MaxUrlLength - TestPictureUrl.Length + 1)}";


        var result = product.AddImage(
            Guid.NewGuid(),
            url,
            "KEY",
            1);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ImageUrlLengthExceeded, result.Error);

        Assert.Empty(product.Images);
    }

    [Fact]
    public void AddImage_WithUrlExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        var expectedUrl = $"{TestPictureUrl}/{new string('A', ProductImage.MaxUrlLength - TestPictureUrl.Length - 1)}";
        var urlBeforeTrimming = $" {expectedUrl} ";

        // Act
        var result = product.AddImage(
            Guid.NewGuid(),
            urlBeforeTrimming,
            "KEY",
            1);

        var expectedImagesCount = 1;

        // Assert
        Assert.True(result.IsSuccess);

        var image = result.Value;

        Assert.Equal(product.Id, image.ProductId);
        Assert.Contains(image, product.Images);

        Assert.Equal(expectedUrl, image.Url);
        Assert.Equal(expectedUrl, product.Images[0].Url);

        Assert.Equal(expectedImagesCount, product.Images.Count);
    }

    [Theory]
    [InlineData("ftp://www.picture.com")]
    [InlineData("ss/ss/ss")]
    public void AddImage_WithInvalidUrl_ReturnsImageUrlInvalidFailure(string url)
    {
        // Arrange
        var product = new ProductBuilder().Build();

        // Act
        var result = product.AddImage(
            Guid.NewGuid(),
            url,
            "KEY",
            1);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ImageUrlInvalid, result.Error);

        Assert.Empty(product.Images);
    }


    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void AddImage_WithNullOrEmptyOrWhitespaceStorageKey_ReturnsImageStorageKeyRequiredFailure(string? storageKey)
    {
        // Arrange
        var product = new ProductBuilder().Build();

        // Act
        var result = product.AddImage(
            Guid.NewGuid(),
            TestPictureUrl,
            storageKey!,
            1);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ImageStorageKeyRequired, result.Error);

        Assert.Empty(product.Images);
    }

    [Fact]
    public void AddImage_WithStorageKeyExceedingMaxLength_ReturnsImageStorageKeyLengthExceededFailure()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        // Act
        var storageKey = new string('A', ProductImage.MaxStorageKeyLength + 1);


        var result = product.AddImage(
            Guid.NewGuid(),
            TestPictureUrl,
            storageKey,
            1);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ImageStorageKeyLengthExceeded, result.Error);

        Assert.Empty(product.Images);
    }

    [Fact]
    public void AddImage_WithStorageKeyExceedingMaxLengthBeforeTrimming_ReturnsSuccess()
    {
        // Arrange
        var product = new ProductBuilder().Build();

        var expectedStorageKey = new string('A', ProductImage.MaxStorageKeyLength);
        var storageKeyBeforeTrimming = $" {expectedStorageKey} ";

        // Act
        var result = product.AddImage(
            Guid.NewGuid(),
            TestPictureUrl,
            storageKeyBeforeTrimming,
            1);

        var expectedImagesCount = 1;

        // Assert
        Assert.True(result.IsSuccess);

        var image = result.Value;

        Assert.Equal(product.Id, image.ProductId);
        Assert.Contains(image, product.Images);

        Assert.Equal(expectedStorageKey, image.StorageKey);
        Assert.Equal(expectedStorageKey, product.Images[0].StorageKey);

        Assert.Equal(expectedImagesCount, product.Images.Count);

    }

    [Fact]
    public void AddImage_WithDuplicatedImageId_ReturnsImageAlreadyExistsFailure()
    {
        // Arrange
        var imageId = Guid.NewGuid();
        var product = new ProductBuilder()
            .WithImages([new ProductImageData(imageId, $"{TestPictureUrl}/11", "KEY#1", 1)])
            .Build();

        var expectedImagesCount = 1;
        // Act
        var result = product.AddImage(
            imageId,
            TestPictureUrl,
            "KEY#2",
            2);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ImageAlreadyExists, result.Error);

        Assert.Equal(expectedImagesCount, product.Images.Count);
    }

    [Fact]
    public void AddImage_WithDuplicatedUrl_ReturnsImageAlreadyExistsFailure()
    {
        // Arrange
        var product = new ProductBuilder()
            .WithImages([new ProductImageData(Guid.NewGuid(), TestPictureUrl, "KEY#1", 1)])
            .Build();

        var expectedImagesCount = 1;
        // Act
        var result = product.AddImage(
            Guid.NewGuid(),
            TestPictureUrl,
            "KEY#2",
            2);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ImageAlreadyExists, result.Error);

        Assert.Equal(expectedImagesCount, product.Images.Count);
    }

    [Fact]
    public void AddImage_WithDuplicatedStorageKey_ReturnsImageAlreadyExistsFailure()
    {
        // Arrange
        var storageKey = "KEY#1";
        var product = new ProductBuilder()
            .WithImages([new ProductImageData(Guid.NewGuid(), $"{TestPictureUrl}/1", storageKey, 1)])
            .Build();

        var expectedImagesCount = 1;

        // Act
        var result = product.AddImage(
            Guid.NewGuid(),
            $"{TestPictureUrl}/2",
            storageKey,
            2);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ImageAlreadyExists, result.Error);

        Assert.Equal(expectedImagesCount, product.Images.Count);
    }

    [Fact]
    public void AddImage_WithDisplayOrderInBetween_ReturnsSuccessAndShiftsAllImagesFromTheSpecifiedDisplayOrderIncreasingByOne()
    {
        // Arrange
        var firstImage = new ProductImageData(Guid.NewGuid(), $"{TestPictureUrl}/1", "KEY#1", 1);
        var secondImage = new ProductImageData(Guid.NewGuid(), $"{TestPictureUrl}/2", "KEY#2", 2);
        var thirdImage = new ProductImageData(Guid.NewGuid(), $"{TestPictureUrl}/3", "KEY#3", 3);

        var product = new ProductBuilder()
            .WithImages([firstImage, secondImage, thirdImage])
            .Build();


        // Act
        var result = product.AddImage(
            Guid.NewGuid(),
            $"{TestPictureUrl}/4",
            "KEY#4",
            2);

        var actualFirstImageDisplayOrder = product.Images.Single(i => i.StorageKey == "KEY#1").DisplayOrder;
        var actualSecondImageDisplayOrder = product.Images.Single(i => i.StorageKey == "KEY#2").DisplayOrder;
        var actualThirdImageDisplayOrder = product.Images.Single(i => i.StorageKey == "KEY#3").DisplayOrder;
        var expectedFourthImageDisplayOrder = 2;
        var expectedImagesCount = 4;

        // Assert
        Assert.True(result.IsSuccess);

        var fourthImage = result.Value;

        Assert.Equal(product.Id, fourthImage.ProductId);
        Assert.Contains(fourthImage, product.Images);


        Assert.Equal(1, actualFirstImageDisplayOrder);
        Assert.Equal(3, actualSecondImageDisplayOrder);
        Assert.Equal(4, actualThirdImageDisplayOrder);
        Assert.Equal(expectedFourthImageDisplayOrder, fourthImage.DisplayOrder);

        Assert.Equal(expectedImagesCount, product.Images.Count);
    }

    [Fact]
    public void AddImage_WithDisplayOrderOne_ReturnsSuccessAndShiftsAllExistingImagesIncreasingByOne()
    {
        // Arrange
        var firstImage = new ProductImageData(Guid.NewGuid(), $"{TestPictureUrl}/1", "KEY#1", 1);
        var secondImage = new ProductImageData(Guid.NewGuid(), $"{TestPictureUrl}/2", "KEY#2", 2);

        var product = new ProductBuilder()
            .WithImages([firstImage, secondImage])
            .Build();

        // Act
        var result = product.AddImage(
            Guid.NewGuid(),
            $"{TestPictureUrl}/new",
            "KEY#NEW",
            1);

        var actualFirstImageDisplayOrder = product.Images.Single(i => i.StorageKey == "KEY#1").DisplayOrder;
        var actualSecondImageDisplayOrder = product.Images.Single(i => i.StorageKey == "KEY#2").DisplayOrder;
        var expectedImagesCount = 3;

        // Assert
        Assert.True(result.IsSuccess);

        var image = result.Value;

        Assert.Equal(product.Id, image.ProductId);
        Assert.Contains(image, product.Images);

        Assert.Equal(1, image.DisplayOrder);
        Assert.Equal(2, actualFirstImageDisplayOrder);
        Assert.Equal(3, actualSecondImageDisplayOrder);

        Assert.Equal(expectedImagesCount, product.Images.Count);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(2, 3)]
    public void AddImage_WithValidParameters_ReturnsSuccess(int imagesCount, int imageDisplayOrder)
    {
        // Arrange
        var imagesData = CreateImagesDataCollection(imagesCount);

        var product = new ProductBuilder()
            .WithImages(imagesData)
            .Build();

        var imageId = Guid.NewGuid();
        var url = TestPictureUrl;
        var storageKey = "KEY#1";
        var expectedImagesCount = imagesCount + 1;

        // Act
        var result = product.AddImage(
            imageId,
            url,
            storageKey,
            imageDisplayOrder);

        // Assert
        Assert.True(result.IsSuccess);

        var image = result.Value;

        Assert.Equal(product.Id, image.ProductId);
        Assert.Contains(image, product.Images);

        Assert.Equal(imageId, image.Id);
        Assert.Equal(url, image.Url);
        Assert.Equal(storageKey, image.StorageKey);
        Assert.Equal(imageDisplayOrder, image.DisplayOrder);

        Assert.Equal(expectedImagesCount, product.Images.Count);
    }

    [Theory]
    [MemberData(nameof(MissingImageIds))]
    public void RemoveImage_WithInvalidOrNonexistentImageId_ReturnsImageNotFoundFailure(Guid imageId)
    {
        // Arrange
        var imagesData = CreateImagesDataCollection(1);

        var product = new ProductBuilder()
            .WithImages(imagesData)
            .Build();

        var expectedImagesCount = 1;
        
        // Act
        var result = product.RemoveImage(imageId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ImageNotFound, result.Error);

        Assert.Equal(expectedImagesCount, product.Images.Count);
    }

    [Fact]
    public void RemoveImage_WithDisplayOrderInBetween_ReturnsSuccessAndShiftsAllImagesFromAndAfterTheSpecifiedDisplayOrderDecreasingByOne()
    {
        // Arrange
        var firstImage = new ProductImageData(Guid.NewGuid(), $"{TestPictureUrl}/1", "KEY#1", 1);
        var secondImage = new ProductImageData(Guid.NewGuid(), $"{TestPictureUrl}/2", "KEY#2", 2);
        var thirdImage = new ProductImageData(Guid.NewGuid(), $"{TestPictureUrl}/3", "KEY#3", 3);
        var fourthImage = new ProductImageData(Guid.NewGuid(), $"{TestPictureUrl}/4", "KEY#4", 4);

        var product = new ProductBuilder()
            .WithImages([firstImage, secondImage, thirdImage, fourthImage])
            .Build();


        // Act
        var result = product.RemoveImage(secondImage.Id);

        var actualFirstImageDisplayOrder = product.Images.Single(i => i.StorageKey == "KEY#1").DisplayOrder;
        var actualThirdImageDisplayOrder = product.Images.Single(i => i.StorageKey == "KEY#3").DisplayOrder;
        var actualFourthImageDisplayOrder = product.Images.Single(i => i.StorageKey == "KEY#4").DisplayOrder;

        var expectedImagesCount = 3;

        // Assert
        Assert.True(result.IsSuccess);

        Assert.DoesNotContain(secondImage.StorageKey, product.Images.Select(i => i.StorageKey));

        Assert.Equal(1, actualFirstImageDisplayOrder);
        Assert.Equal(2, actualThirdImageDisplayOrder);
        Assert.Equal(3, actualFourthImageDisplayOrder);

        Assert.Equal(expectedImagesCount, product.Images.Count);
    }

    [Fact]
    public void RemoveImage_WithDisplayOrderOne_ReturnsSuccessAndShiftsAllExistingImagesDecreasingByOne()
    {
        // Arrange
        var firstImage = new ProductImageData(Guid.NewGuid(), $"{TestPictureUrl}/1", "KEY#1", 1);
        var secondImage = new ProductImageData(Guid.NewGuid(), $"{TestPictureUrl}/2", "KEY#2", 2);
        var thirdImage = new ProductImageData(Guid.NewGuid(), $"{TestPictureUrl}/3", "KEY#3", 3);
        var fourthImage = new ProductImageData(Guid.NewGuid(), $"{TestPictureUrl}/4", "KEY#4", 4);

        var product = new ProductBuilder()
            .WithImages([firstImage, secondImage, thirdImage, fourthImage])
            .Build();


        // Act
        var result = product.RemoveImage(firstImage.Id);

        var actualSecondImageDisplayOrder = product.Images.Single(i => i.StorageKey == "KEY#2").DisplayOrder;
        var actualThirdImageDisplayOrder = product.Images.Single(i => i.StorageKey == "KEY#3").DisplayOrder;
        var actualFourthImageDisplayOrder = product.Images.Single(i => i.StorageKey == "KEY#4").DisplayOrder;

        var expectedImagesCount = 3;

        // Assert
        Assert.True(result.IsSuccess);

        Assert.DoesNotContain(firstImage.StorageKey, product.Images.Select(i => i.StorageKey));

        Assert.Equal(1, actualSecondImageDisplayOrder);
        Assert.Equal(2, actualThirdImageDisplayOrder);
        Assert.Equal(3, actualFourthImageDisplayOrder);

        Assert.Equal(expectedImagesCount, product.Images.Count);
    }

    [Fact]
    public void RemoveImage_WithLastImage_ReturnsSuccessAndKeepsRemainingDisplayOrdersUnchanged()
    {
        // Arrange
        var imagesData = CreateImagesDataCollection(3);

        var product = new ProductBuilder()
            .WithImages(imagesData)
            .Build();

        var firstImage = product.Images.Single(i => i.DisplayOrder == 1);
        var secondImage = product.Images.Single(i => i.DisplayOrder == 2);
        var lastImage = product.Images.Single(i => i.DisplayOrder == 3);

        // Act
        var result = product.RemoveImage(lastImage.Id);
        var expectedImagesCount = 2;

        // Assert
        Assert.True(result.IsSuccess);

        Assert.DoesNotContain(lastImage.Id, product.Images.Select(i => i.Id));

        Assert.Contains(firstImage, product.Images);
        Assert.Contains(secondImage, product.Images);

        Assert.Equal(1, firstImage.DisplayOrder);
        Assert.Equal(2, secondImage.DisplayOrder);

        Assert.Equal(expectedImagesCount, product.Images.Count);
    }

    private static List<ProductImageData> CreateImagesDataCollection(int count)
    {
        List<ProductImageData> imagesData = [];
        var i = 1;


        while (i <= count && i <= Product.MaxGalleryImages)
        {
            var image = new ProductImageData(
                Guid.NewGuid(),
                $"{TestPictureUrl}/{i}",
                $"Key#{i}",
                i);

            imagesData.Add(image);
            i++;
        }

        return imagesData;
    }
}
