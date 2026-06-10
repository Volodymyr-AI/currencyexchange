using CurrencyExchange.Models;

namespace CurrencyExchange.API.Services;

public interface IQueueService
{
    Task AddLotAsync(CreateLotRequest request);
    Task<List<LotResponse>> GetLotsByCurrencyAsync(CurrencyType currencyType);
    Task<bool> BuyLotAsync(Guid lotId);
}
