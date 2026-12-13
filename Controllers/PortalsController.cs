using Microsoft.AspNetCore.Mvc;
using ShopSmart.Models;
using ShopSmart.Services;

namespace ShopSmart.Controllers;

public class PortalsController : Controller
{
    private readonly MarketplaceService _store;

    public PortalsController(MarketplaceService store)
    {
        _store = store;
    }

    public IActionResult Seller()
    {
        ViewBag.Orders = _store.Orders;
        return View(_store.Products);
    }

    [HttpPost]
    public IActionResult AddProduct(string title, string category, string sku, decimal price, int stock, string description)
    {
        _store.Products.Insert(0, new Product
        {
            Id = $"prod-{Guid.NewGuid():N}"[..12],
            Title = title,
            Category = category,
            Sku = string.IsNullOrWhiteSpace(sku) ? "AT-NEW-001" : sku,
            Price = price,
            Stock = stock,
            Seller = "Atlas Tech Store",
            City = "Casablanca",
            Rating = 5.0,
            ReviewCount = 1,
            ImageUrl = _store.Products.First().ImageUrl,
            Description = description ?? string.Empty
        });
        return RedirectToAction(nameof(Seller));
    }

    [HttpPost]
    public IActionResult DeleteProduct(string id)
    {
        _store.Products.RemoveAll(p => p.Id == id);
        return RedirectToAction(nameof(Seller));
    }

    public IActionResult Admin()
    {
        ViewBag.ProductCount = _store.Products.Count;
        ViewBag.OrderCount = _store.Orders.Count;
        return View(_store.PendingSellers);
    }

    [HttpPost]
    public IActionResult DecideSeller(string id, string decision)
    {
        var req = _store.PendingSellers.FirstOrDefault(r => r.Id == id);
        if (req is not null) req.Status = decision;
        return RedirectToAction(nameof(Admin));
    }
}
