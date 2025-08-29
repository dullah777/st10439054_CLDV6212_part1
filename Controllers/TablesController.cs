using Microsoft.AspNetCore.Mvc;
using ABC.Retail.StorageApp.Services;

public class TablesController : Controller
{
    private readonly TableStorageService _svc;
    public TablesController(TableStorageService svc) { _svc = svc; }

    public async Task<IActionResult> Index()
    {
        await _svc.AddSampleCustomersIfEmptyAsync();
        await _svc.AddSampleProductsIfEmptyAsync();
        ViewBag.Customers = _svc.ListCustomers().ToList();
        ViewBag.Products = _svc.ListProducts().ToList();
        return View();
    }
}
