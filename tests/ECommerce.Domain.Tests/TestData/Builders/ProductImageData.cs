namespace ECommerce.Domain.Tests.TestData.Builders;

public sealed record ProductImageData(
    Guid Id,
    string Url,
    string StorageKey,
    int DisplayOrder);
