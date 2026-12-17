using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.ProductAggregate;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Features.ProductTypes.Specifications;
using MediatR;

namespace ECommerce.UseCases.Features.ProductTypes.Commands.DeleteType;

public sealed class DeleteTypeCommandHandler(
    IRepository<ProductType> typesRepository,
    IRepository<Product> productsRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteTypeCommand, Result>
{
    public async Task<Result> Handle(DeleteTypeCommand request, CancellationToken cancellationToken)
    {
        var type = await typesRepository.FirstOrDefaultAsync(
            new TypeByIdSpecification(request.Id),
            cancellationToken);

        if (type is null)
            return Result.Failure(TypeErrors.NotFound);

        var hasProducts = await productsRepository.AnyAsync(
            new ProductsByTypeIdSpecification(request.Id),
            cancellationToken);

        if (hasProducts)
            return Result.Failure(TypeErrors.InUse);

        typesRepository.Delete(type);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
