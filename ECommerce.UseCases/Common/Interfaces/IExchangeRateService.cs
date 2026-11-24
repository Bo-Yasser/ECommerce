using ECommerce.Domain.Common;
using ECommerce.UseCases.Common.Models;

namespace ECommerce.UseCases.Common.Interfaces;

public interface IExchangeRateService
{
    Task<Result<ExchangeRateQuote>> GetRateAsync(
        string baseCurrency,
        string quoteCurrency,
        CancellationToken cancellationToken = default);
}
