using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.Pricing;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Exceptions;
using ECommerce.UseCases.Common.Options;
using ECommerce.UseCases.Common.Utilities;
using ECommerce.UseCases.Features.DeliveryMethods.Specifications;
using MediatR;
using Microsoft.Extensions.Options;

namespace ECommerce.UseCases.Features.DeliveryMethods.Commands.UpdateDeliveryMethod;

public sealed class UpdateDeliveryMethodCommandHandler(
    IRepository<DeliveryMethod> repository,
    IUnitOfWork unitOfWork,
    IOptions<CurrencySettings> currencySettings) : IRequestHandler<UpdateDeliveryMethodCommand, Result>
{
    public async Task<Result> Handle(UpdateDeliveryMethodCommand request, CancellationToken cancellationToken)
    {
        var deliveryMethod = await repository.FirstOrDefaultAsync(
            new DeliveryMethodByIdSpecification(request.Id),
            cancellationToken);

        if (deliveryMethod is null)
            return Result.Failure(DeliveryMethodErrors.NotFound);

        if (!deliveryMethod.RowVersion.SequenceEqual(request.RowVersion))
            return Result.Failure(DeliveryMethodErrors.ConcurrencyConflict);

        var nameExists = await repository.AnyAsync(
            new DeliveryMethodByNameSpecification(request.Name, request.Id),
            cancellationToken);
        if (nameExists)
            return Result.Failure(DeliveryMethodErrors.NameAlreadyExists);

        IReadOnlyList<CurrencyPriceOverride>? overridesToApply = null;

        if (request.PriceOverrides is not null)
        {
            var overridesResult = CurrencyPriceOverrideFactory.Create(
                request.PriceOverrides,
                currencySettings.Value);

            if (overridesResult.IsFailure)
                return Result.Failure(overridesResult.Error!);

            overridesToApply = overridesResult.Value;
        }

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var updateResult = deliveryMethod.Update(
                name: request.Name,
                basePrice: request.BasePriceUsd,
                estimatedDeliveryTime: request.EstimatedDeliveryTime,
                description: request.Description,
                isAvailable: request.IsAvailable,
                displayOrder: request.DisplayOrder,
                overridesToApply);

            if (updateResult.IsFailure)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure(updateResult.Error!);
            }

            await unitOfWork.CommitTransactionAsync(cancellationToken);
            return Result.Success();
        }
        catch (ConcurrencyConflictException)
        {
            return Result.Failure(DeliveryMethodErrors.ConcurrencyConflict);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
