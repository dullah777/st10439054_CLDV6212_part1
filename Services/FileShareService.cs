using Azure.Storage.Files.Shares;
using ABC.Retail.StorageApp.Options;

namespace ABC.Retail.StorageApp.Services;

public class FileShareService
{
    private readonly ShareClient _share;

    public FileShareService(AzureStorageOptions opt)
    {
        _share = new ShareClient(opt.ConnectionString, opt.FileShare);
        _share.CreateIfNotExists();
    }

    public async Task UploadAsync(IFormFile file)
    {
        var dir = _share.GetRootDirectoryClient();
        //await dir.CreateIfNotExistsAsync();
        var safeName = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Path.GetFileName(file.FileName)}";
        var f = dir.GetFileClient(safeName);
        using var s = file.OpenReadStream();
        await f.CreateAsync(file.Length);
        await f.UploadRangeAsync(new Azure.HttpRange(0, file.Length), s);
    }

    public async Task<string[]> ListAsync()
    {
        var dir = _share.GetRootDirectoryClient();
        var list = new List<string>();
        await foreach (var item in dir.GetFilesAndDirectoriesAsync())
            if (!item.IsDirectory) list.Add(item.Name);
        return list.ToArray();
    }
}
