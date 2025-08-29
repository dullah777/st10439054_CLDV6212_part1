using Azure.Storage.Queues;
using System.Text.Json;
using ABC.Retail.StorageApp.Options;

namespace ABC.Retail.StorageApp.Services;

public class QueueStorageService
{
    private readonly QueueClient _transactions;
    private readonly QueueClient _inventory;

    public QueueStorageService(AzureStorageOptions opt)
    {
        var svc = new QueueServiceClient(opt.ConnectionString);
        _transactions = svc.GetQueueClient(opt.Queues.Transactions); _transactions.CreateIfNotExists();
        _inventory = svc.GetQueueClient(opt.Queues.Inventory); _inventory.CreateIfNotExists();
    }

    public async Task SeedIfEmptyAsync()
    {
        if ((await _transactions.PeekMessagesAsync(1)).Value.Length == 0)
        {
            for (int i = 1; i <= 5; i++)
                await _transactions.SendMessageAsync(JsonSerializer.Serialize(new
                {
                    type = "order",
                    orderId = $"ORD{i:000}",
                    item = "USB-C Cable",
                    qty = 1,
                    action = "reserve"
                }));
        }
        if ((await _inventory.PeekMessagesAsync(1)).Value.Length == 0)
        {
            for (int i = 1; i <= 5; i++)
                await _inventory.SendMessageAsync(JsonSerializer.Serialize(new
                {
                    type = "inventory",
                    sku = $"SKU{i:000}",
                    delta = +10,
                    reason = "initial-load"
                }));
        }
    }

    public async Task<string[]> PeekAsync(string which, int n = 10)
    {
        var q = which == "transactions" ? _transactions : _inventory;
        var msgs = await q.PeekMessagesAsync(n);
        return msgs.Value.Select(m => m.MessageText).ToArray();
    }
}
