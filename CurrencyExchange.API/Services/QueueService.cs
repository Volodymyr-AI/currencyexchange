using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using CurrencyExchange.Models;
using System.Text.Json;

namespace CurrencyExchange.API.Services;

public class QueueService : IQueueService
{
    private const string QueueName = "currency-exchange-lots";
    private const int PeekLimit = 32;
    private const int MaxLotsPerResponse = 10;
    private static readonly TimeSpan LotTimeToLive = TimeSpan.FromHours(24);

    private readonly QueueClient _queueClient;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public QueueService(IConfiguration configuration)
    {
        var connectionString = configuration["AzureStorageConnectionString"]
            ?? throw new InvalidOperationException("AzureStorageConnectionString is not configured.");

        _queueClient = new QueueClient(connectionString, QueueName, new QueueClientOptions
        {
            MessageEncoding = QueueMessageEncoding.Base64
        });

        _queueClient.CreateIfNotExists();
    }

    public async Task AddLotAsync(CreateLotRequest request)
    {
        var lot = new CurrencyLot
        {
            CurrencyType = request.CurrencyType,
            Amount = request.Amount,
            SellerLastName = request.SellerLastName
        };

        var json = JsonSerializer.Serialize(lot, _jsonOptions);
        await _queueClient.SendMessageAsync(json, visibilityTimeout: TimeSpan.Zero, timeToLive: LotTimeToLive);
    }

    public async Task<List<LotResponse>> GetLotsByCurrencyAsync(CurrencyType currencyType)
    {
        var response = await _queueClient.PeekMessagesAsync(PeekLimit);
        var result = new List<LotResponse>();

        foreach (PeekedMessage msg in response.Value)
        {
            if (result.Count >= MaxLotsPerResponse)
                break;

            var lot = JsonSerializer.Deserialize<CurrencyLot>(msg.MessageText, _jsonOptions);
            if (lot?.CurrencyType == currencyType)
            {
                result.Add(MapToResponse(lot));
            }
        }

        return result;
    }

    public async Task<bool> BuyLotAsync(Guid lotId)
    {
        // Receive messages with a short lock window so they briefly become invisible
        var response = await _queueClient.ReceiveMessagesAsync(
            maxMessages: PeekLimit,
            visibilityTimeout: TimeSpan.FromSeconds(30));

        bool found = false;

        foreach (QueueMessage msg in response.Value)
        {
            var lot = JsonSerializer.Deserialize<CurrencyLot>(msg.MessageText, _jsonOptions);

            if (lot?.Id == lotId)
            {
                await _queueClient.DeleteMessageAsync(msg.MessageId, msg.PopReceipt);
                found = true;
            }
            else
            {
                // Immediately restore visibility for messages we are not buying
                await _queueClient.UpdateMessageAsync(msg.MessageId, msg.PopReceipt, visibilityTimeout: TimeSpan.Zero);
            }
        }

        return found;
    }

    private static LotResponse MapToResponse(CurrencyLot lot) => new()
    {
        Id = lot.Id,
        CurrencyType = lot.CurrencyType,
        Amount = lot.Amount,
        SellerLastName = lot.SellerLastName,
        CreatedAt = lot.CreatedAt
    };
}
