using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.ProductAggregate;

namespace ECommerce.Domain.Entities;

public class ProductBrand : BaseEntity
{
    public string Name { get; private set; } = null!;
    // ProductBrand One Type include Many Products 1:M
    private readonly List<Product> _products = [];
    public IReadOnlyList<Product> Products => _products.AsReadOnly();


    public const int MaxNameLength = 100;
    private ProductBrand() { }
    public static Result<ProductBrand> Create(Guid id, string name)
    {
        if (id == Guid.Empty)
            return Result<ProductBrand>.Failure(BrandErrors.InvalidId);

        var brand = new ProductBrand() { Id = id};
        var nameResult = brand.SetName(name);
        if (nameResult.IsFailure)
            return Result<ProductBrand>.Failure(nameResult.Error!);

        return Result<ProductBrand>.Success(brand);
    }

    public Result Update(string name)
    {
        var nameResult = SetName(name);
        if (nameResult.IsFailure)
            return Result.Failure(nameResult.Error!);
        return Result.Success();
    }

    private Result SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) 
            return Result.Failure(BrandErrors.NameRequired);

        name = name.Trim();

        if (name.Length > MaxNameLength) 
            return Result.Failure(BrandErrors.NameLengthExceeded);

        Name = name;
        return Result.Success();
    }

}