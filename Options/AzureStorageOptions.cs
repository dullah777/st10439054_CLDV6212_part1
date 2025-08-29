namespace ABC.Retail.StorageApp.Options;

public class AzureStorageOptions
{
    public string ConnectionString { get; set; } = "";
    public string BlobContainer { get; set; } = "";
    public string FileShare { get; set; } = "";
    public TablesOptions Tables { get; set; } = new();
    public QueuesOptions Queues { get; set; } = new();

    public class TablesOptions { public string Customers { get; set; } = ""; public string Products { get; set; } = ""; }
    public class QueuesOptions { public string Transactions { get; set; } = ""; public string Inventory { get; set; } = ""; }
}
