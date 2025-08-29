using Microsoft.AspNetCore.Mvc;
using ABC.Retail.StorageApp.Services;

public class FilesController : Controller
{
    private readonly FileShareService _svc;
    public FilesController(FileShareService svc) { _svc = svc; }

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
        var list = await _svc.ListAsync();
        return View(list);
    }
}
