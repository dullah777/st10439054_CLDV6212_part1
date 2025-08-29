using Microsoft.AspNetCore.Mvc;
using ABC.Retail.StorageApp.Services;

public class BlobsController : Controller
{
    private readonly BlobStorageService _svc;
    public BlobsController(BlobStorageService svc) { _svc = svc; }

    [HttpGet] public IActionResult Index() => View();

    [HttpPost]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file != null) await _svc.UploadAsync(file);
        return RedirectToAction(nameof(List));
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var names = new List<string>();
        await foreach (var n in _svc.ListAsync()) names.Add(n);
        return View(names);
    }
}
