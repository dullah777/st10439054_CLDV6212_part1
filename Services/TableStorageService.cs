using Azure;
using Azure.Data.Tables;
using ABC.Retail.StorageApp.Options;

namespace ABC.Retail.StorageApp.Services;

public class CustomerEntity : ITableEntity
{
    public string PartitionKey { get; set; } = "Customer";
    public string RowKey { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
}
public class ProductEntity : ITableEntity
{
    public string PartitionKey { get; set; } = "Product";
    public string RowKey { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = "";
    public decimal Price { get; set; }
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
}

public class TableStorageService
{
    private readonly TableClient _customers;
    private readonly TableClient _products;

    public TableStorageService(AzureStorageOptions opt)
    {
        var svc = new TableServiceClient(opt.ConnectionString);
        _customers = svc.GetTableClient(opt.Tables.Customers); _customers.CreateIfNotExists();
        _products = svc.GetTableClient(opt.Tables.Products); _products.CreateIfNotExists();
    }

    public async Task AddSampleCustomersIfEmptyAsync()
    {
        var page = _customers.Query<CustomerEntity>(maxPerPage: 1).AsPages().FirstOrDefault();
        if (page == null || !page.Values.Any())
        {
            var seed = new[]
            {
                new CustomerEntity{ Name="Aisha Khan",  Email="aisha@example.com"},
                new CustomerEntity{ Name="Tumi Dlamini",Email="tumi@example.com"},
                new CustomerEntity{ Name="Lerato M",    Email="lerato@example.com"},
                new CustomerEntity{ Name="David N",     Email="david@example.com"},
                new CustomerEntity{ Name="Farah P",     Email="farah@example.com"},
            };
            foreach (var c in seed) await _customers.AddEntityAsync(c);
        }
    }
    public async Task AddSampleProductsIfEmptyAsync()
    {
        var page = _products.Query<ProductEntity>(maxPerPage: 1).AsPages().FirstOrDefault();
        if (page == null || !page.Values.Any())
        {
            var seed = new[]
            {
                new ProductEntity{ Title="USB-C Cable",     Price=149.00m },
                new ProductEntity{ Title="Bluetooth Mouse", Price=299.00m },
                new ProductEntity{ Title="Laptop Stand",    Price=399.00m },
                new ProductEntity{ Title="Headphones",      Price=799.00m },
                new ProductEntity{ Title="Webcam",          Price=499.00m },
            };
            foreach (var p in seed) await _products.AddEntityAsync(p);
        }
    }
    public Pageable<CustomerEntity> ListCustomers() => _customers.Query<CustomerEntity>();
    public Pageable<ProductEntity> ListProducts() => _products.Query<ProductEntity>();
}
