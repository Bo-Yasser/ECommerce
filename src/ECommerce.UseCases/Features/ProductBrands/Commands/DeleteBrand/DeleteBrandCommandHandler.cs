using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.ProductAggregate;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Features.ProductBrands.Specifications;
using MediatR;

namespace ECommerce.UseCases.Features.ProductBrands.Commands.DeleteBrand;

public sealed class DeleteBrandCommandHandler(
    IRepository<ProductBrand> brandsRepository,
    IRepository<Product> productsRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteBrandCommand, Result>
{
    public async Task<Result> Handle(DeleteBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = await brandsRepository.FirstOrDefaultAsync(
            new BrandByIdSpecification(request.Id),
            cancellationToken);

        if (brand is null)
            return Result.Failure(BrandErrors.NotFound);

        var hasProducts = await productsRepository.AnyAsync(
            new ProductsByBrandIdSpecification(request.Id),
            cancellationToken);

        if (hasProducts)
            return Result.Failure(BrandErrors.InUse);

        brandsRepository.Delete(brand);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
