using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Entities.OrderAggregate;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common.Exceptions;
using ECommerce.UseCases.Features.Orders.Specifications;
using MediatR;

namespace ECommerce.UseCases.Features.Orders.Commands.ShipOrder;

public sealed class ShipOrderCommandHandler(
    IRepository<Order> repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ShipOrderCommand, Result>
{
    public async Task<Result> Handle(ShipOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await repository.FirstOrDefaultAsync(
            new OrderByIdSpecification(request.OrderId),
            cancellationToken);

        if (order is null)
            return Result.Failure(OrderErrors.NotFound);

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {

            if (!order.RowVersion.SequenceEqual(request.RowVersion))
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure(OrderErrors.ConcurrencyConflict);
            }

            var shipResult = order.Ship(request.Carrier, request.TrackingNumber);
            if (shipResult.IsFailure)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure(shipResult.Error!);
            }

            await unitOfWork.CommitTransactionAsync(cancellationToken);
            return Result.Success();
        }
        catch (ConcurrencyConflictException)
        {
            return Result.Failure(OrderErrors.ConcurrencyConflict);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
