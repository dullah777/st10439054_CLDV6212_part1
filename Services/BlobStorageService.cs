using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using ABC.Retail.StorageApp.Options;

namespace ABC.Retail.StorageApp.Services;

public class BlobStorageService
{
    private readonly BlobContainerClient _container;

    public BlobStorageService(AzureStorageOptions opt)
    {
        var svc = new BlobServiceClient(opt.ConnectionString);
        _container = svc.GetBlobContainerClient(opt.BlobContainer);
        _container.CreateIfNotExists(PublicAccessType.None);
    }

    public async Task UploadAsync(IFormFile file)
    {
        var name = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Path.GetFileName(file.FileName)}";
        var blob = _container.GetBlobClient(name);
        using var s = file.OpenReadStream();
        await blob.UploadAsync(s, new BlobHttpHeaders { ContentType = file.ContentType });
    }

    public async IAsyncEnumerable<string> ListAsync()
    {
        await foreach (var item in _container.GetBlobsAsync())
            yield return item.Name;
    }
}
