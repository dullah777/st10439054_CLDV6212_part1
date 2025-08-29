using Microsoft.AspNetCore.Mvc;
using ABC.Retail.StorageApp.Services;

public class QueuesController : Controller
{
    private readonly QueueStorageService _svc;
    public QueuesController(QueueStorageService svc) { _svc = svc; }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        await _svc.SeedIfEmptyAsync();
        ViewBag.Transactions = await _svc.PeekAsync("transactions");
        ViewBag.Inventory = await _svc.PeekAsync("inventory");
        return View();
    }
}
