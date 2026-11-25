using ECommerce.Domain.Entities.OrderAggregate;

namespace ECommerce.UseCases.Features.Orders.Responses;

public sealed record ExchangeRateQuoteResponse(
    string BaseCurrency,
    string QuoteCurrency,
    decimal Rate,
    DateOnly RateDate,
    string Provider)
{
    public static ExchangeRateQuoteResponse? From(OrderExchangeRateSnapshot? snapshot)
    {
        if (snapshot is null)
            return null;

        return new ExchangeRateQuoteResponse(
            snapshot.BaseCurrency,
            snapshot.QuoteCurrency,
            snapshot.Rate,
            snapshot.RateDate,
            snapshot.Provider);
    }
}