using ECommerce.Domain.Entities.StockAggregate;

namespace ECommerce.Domain.Tests.TestData.Builders;

public sealed class StockBuilder
{
    private int _initialQuantity = 0;

    public StockBuilder WithQuantity(int quantity)
    {
        _initialQuantity = quantity;
        return this;
    }

    public Stock Build()
    {
        var result = Stock.Create(
            id: Guid.NewGuid(),
            productId: Guid.NewGuid(),
            initialQuantity: _initialQuantity);

        if (result.IsFailure)
        {
            var error = result.Error!;
            throw new InvalidOperationException($"Failed to create Stock test data: {error.Code} - {error.Message}");
        }

        return result.Value!;
    }
}
